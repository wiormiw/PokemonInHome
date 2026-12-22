using PokemonInHome.Application.Abstractions.Messaging;

namespace PokemonInHome.Application.Staff.ListPlayers;

public sealed record ListPlayersQuery(string? Search) : IQuery<PlayerRowResponse[]>;
