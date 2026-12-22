namespace PokemonInHome.Application.Staff.GetOverview;

public sealed record OverviewResponse(int Players, int NewThisWeek, int Online, int OpenReports);
