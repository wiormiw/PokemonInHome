using PokemonInHome.Domain.Results;

namespace PokemonInHome.Domain.Battles;

/// <summary>All refusals about battles, in one place. The codes are public API: do not change them.</summary>
public static class BattleErrors
{
    public static NotFoundError NotFound(BattleId id) => new("battle.not_found", $"You have no battle {id}.");

    public static ConflictError NotPending => new("battle.not_pending", "This challenge is answered already, or it expired.");

    public static ConflictError NotActive => new("battle.not_active", "This battle is not running.");

    public static ConflictError NotAllowed => new("battle.not_allowed", "Only the other player can do this.");

    public static ConflictError AlreadyChallenged => new("battle.already_challenged", "You have an open challenge. Cancel it first.");

    public static ConflictError OpponentOffline => new("battle.opponent_offline", "This trainer is not online now.");

    public static ConflictError AlreadyFighting => new("battle.already_fighting", "One of the players is in a battle.");

    public static ConflictError TeamChanged => new("battle.team_changed", "The challenger does not have all Pokémon of the team any more.");

    public static ConflictError WrongTurn(int turn) => new("battle.wrong_turn", $"This battle is in turn {turn}.");

    public static ConflictError AlreadyChosen => new("battle.already_chosen", "You chose for this turn already.");

    public static ConflictError TooLate => new("battle.too_late", "The time for this turn is over.");

    public static ConflictError MoveNotPossible => new("battle.move_not_possible", "This Pokémon has no second type, or you cannot switch to that one.");
}
