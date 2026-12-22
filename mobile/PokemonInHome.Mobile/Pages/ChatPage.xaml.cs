namespace PokemonInHome.Phone.Pages;

public partial class ChatPage : GamePage
{
    public ChatPage(Game game) : base(new ChatModel(game))
    {
        InitializeComponent();
        var lines = ((ChatModel)Model).Lines;
        lines.CollectionChanged += (_, e) =>
        {
            // To the newest message, but not when the player asked for the older ones.
            if (e.NewItems is not null && e.NewStartingIndex == lines.Count - 1) ToEnd();
        };
        // The keyboard takes half of the list, and the newest message is in that half.
        Talk.SizeChanged += (_, _) => ToEnd();
    }

    /// <summary>A moment later, when the list knows its new size.</summary>
    private void ToEnd() => Dispatcher.DispatchDelayed(TimeSpan.FromMilliseconds(80), () =>
    {
        if (((ChatModel)Model).Lines.Count is > 0 and var count) Talk.ScrollTo(count - 1, position: ScrollToPosition.End, animate: false);
    });

    private void Touch(object? sender, TappedEventArgs e) => ((ChatModel)Model).ReportCommand.Execute((ChatLine)((BindableObject)sender!).BindingContext);
}
