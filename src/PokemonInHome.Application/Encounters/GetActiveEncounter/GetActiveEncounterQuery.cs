using PokemonInHome.Application.Abstractions.Messaging;

namespace PokemonInHome.Application.Encounters.GetActiveEncounter;

public sealed record GetActiveEncounterQuery : IQuery<EncounterResponse>;
