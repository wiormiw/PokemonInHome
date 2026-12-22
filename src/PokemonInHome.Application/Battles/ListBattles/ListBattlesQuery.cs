using PokemonInHome.Application.Abstractions.Messaging;

namespace PokemonInHome.Application.Battles.ListBattles;

public sealed record ListBattlesQuery : IQuery<BattlesResponse>;
