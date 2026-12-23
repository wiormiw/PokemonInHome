namespace PokemonInHome.Phone.Pages;

public partial class BattleLogPage : GamePage
{
    public BattleLogPage(Game game) : base(new BattleLogModel(game)) => InitializeComponent();
}
