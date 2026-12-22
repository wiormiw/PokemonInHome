using PokemonInHome.Domain.Species;

namespace PokemonInHome.Domain.Battles;

/// <summary>One step of a turn, in order, so a client can play it back.</summary>
public sealed record TurnEvent(
    TurnEventKind Kind, bool ByChallenger, int Slot, PokemonType? Type = null, int Damage = 0, double Effectiveness = 1, bool Missed = false, int Healed = 0);
