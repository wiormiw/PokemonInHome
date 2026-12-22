using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Application.Encounters.StartEncounter;

/// <param name="Place">Where the player looks. Null: the player goes to the legendary Pokémon that is near.</param>
public sealed record StartEncounterCommand(Place? Place) : ICommand<EncounterResponse>;
