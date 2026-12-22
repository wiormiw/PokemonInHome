namespace PokemonInHome.Phone.Pages;

public sealed record ChatLine(Message One, bool IsMine, string Text, string? Picture)
{
    public LayoutOptions Side => IsMine ? LayoutOptions.End : LayoutOptions.Start;

    public bool HasPicture => Picture is not null;

    public string Time => One.At.LocalDateTime.Date == DateTime.Today ? One.At.LocalDateTime.ToShortTimeString() : One.At.LocalDateTime.ToString("g", System.Globalization.CultureInfo.CurrentCulture);
}
