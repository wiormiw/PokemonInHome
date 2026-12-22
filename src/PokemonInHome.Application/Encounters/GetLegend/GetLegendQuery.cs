using PokemonInHome.Application.Abstractions.Messaging;

namespace PokemonInHome.Application.Encounters.GetLegend;

public sealed record GetLegendQuery : IQuery<LegendResponse>;
