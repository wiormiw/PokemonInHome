using PokemonInHome.Application.Abstractions.Messaging;

namespace PokemonInHome.Application.Staff.GetOverview;

public sealed record GetOverviewQuery : IQuery<OverviewResponse>;
