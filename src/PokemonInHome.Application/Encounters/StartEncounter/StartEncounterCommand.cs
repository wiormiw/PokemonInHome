using PokemonInHome.Application.Abstractions.Messaging;

namespace PokemonInHome.Application.Encounters.StartEncounter;

public sealed record StartEncounterCommand : ICommand<EncounterResponse>;
