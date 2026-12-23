using System.Text.Json;

namespace PokemonInHome.Mobile;

// The answers of the server, by hand from its contracts, the same as client/src/lib/api.ts.
// Kinds and states stay text, so an app on a phone still reads an answer with a new one.
public sealed record Passport(int TrainerId, string TrainerName, string Hometown, string Region, IReadOnlyList<string> OpenRegions, bool CanOpenRegion, JsonElement? Look = null);

/// <summary>A legend has no place.</summary>
public sealed record Species(int Id, string Name, int CaptureRate, string Region, string? Place, string Type1, string? Type2, string Cover);

public sealed record Pokedex(IReadOnlyList<PokedexEntry> Entries);

public sealed record PokedexEntry(int SpeciesId, DateTimeOffset? CaughtAt, bool HasShiny);

public sealed record Encounter(Guid Id, int SpeciesId, int Level, DateTimeOffset ExpiresAt, bool IsShiny, int InBox = 0);

/// <summary>Lost: the throw did not count, and it still stands there. Gone: it walked away before the throw.</summary>
public sealed record ThrowResult(string Outcome, Guid? PokemonId);

public sealed record Nature(string Name, string? More, string? Less);

public sealed record Owned(Guid Id, int SpeciesId, int Level, DateTimeOffset CaughtAt, bool IsShiny, string? Nickname, string OriginalTrainer, Nature Nature);

public sealed record Page<T>(IReadOnlyList<T> Items, int TotalCount);

/// <summary>State: Friend, Asked or AskedYou.</summary>
public sealed record Friend(string TrainerName, int TrainerId, string State, bool IsOnline, JsonElement? Look = null);

public sealed record Gift(Guid Id, string From, int SpeciesId, bool IsShiny);

public sealed record ShownPokemon(Guid Id, int SpeciesId, int Level, bool IsShiny, string? Nickname);

/// <summary>State: Open, Accepted, Rejected or Cancelled.</summary>
public sealed record Trade(Guid Id, string Proposer, string Recipient, string State, ShownPokemon Offered, ShownPokemon Requested);

public sealed record Trades(IReadOnlyList<Trade> Open, IReadOnlyList<Trade> Closed);

public sealed record Message(Guid Id, string From, string? Text, ShownPokemon? Pokemon, DateTimeOffset At);

/// <summary>State: Pending, Active, Finished, Declined, Expired or NoTeam.</summary>
public sealed record BattleSummary(Guid Id, string State, string Challenger, string Opponent);

public sealed record FinishedBattle(Guid Id, string Challenger, string Opponent, string? Winner, DateTimeOffset CreatedAt, IReadOnlyList<TeamMember> ChallengerTeam, IReadOnlyList<TeamMember> OpponentTeam);

public sealed record TeamMember(int SpeciesId, bool IsShiny, bool HasFainted);

public sealed record BattleRecord(int Won, int Lost, int Drawn, IReadOnlyList<BattleSummary> Open, IReadOnlyList<FinishedBattle> Finished, IReadOnlyList<Guid> LastTeam);

/// <summary>Moves and HealsLeft are only there for my own.</summary>
public sealed record Fighter(int Slot, Guid PokemonId, int SpeciesId, string Type1, string? Type2, int Hp, int MaxHp, bool IsShiny, bool IsSlowed, IReadOnlyList<string>? Moves, int? HealsLeft);

public sealed record BattleSide(string Trainer, bool Ready, int ActiveSlot, IReadOnlyList<Fighter> Team);

/// <summary>Kind: Attack, Faint, Switch, Heal or Slowed.</summary>
public sealed record TurnEvent(string Kind, bool ByChallenger, int Slot, string? Type, int? Damage, double? Effectiveness, bool? Missed, int? Healed);

/// <summary>Without a winner at the end it is a draw.</summary>
public sealed record Battle(Guid Id, string State, int Turn, DateTimeOffset Deadline, BattleSide Challenger, BattleSide Opponent, string? Winner, IReadOnlyList<TurnEvent> LastTurn);

public sealed record Tokens(string AccessToken, int ExpiresIn, string RefreshToken);

public sealed record Problem(string? Code, string? Detail, string? Title, Dictionary<string, string[]>? Errors);

public sealed record LoginRequest(string Email, string Password);

public sealed record RegisterRequest(string Email, string Password, string TrainerName, string Hometown);

public sealed record RefreshRequest(string RefreshToken);

public sealed record DeleteAccountRequest(string Password);

public sealed record LegendNear(bool IsNear);

public sealed record EncounterRequest(string Place);

public sealed record TrainerRequest(string TrainerName);

public sealed record NicknameRequest(string? Nickname);

public sealed record MessageRequest(string? Text, Guid? PokemonId = null);

public sealed record GroupRequest(string Name);

public sealed record Created(Guid Id);

public sealed record CardCode(string Code);

/// <summary>The first member can send others away. An invite is a group that I did not answer yet.</summary>
public sealed record Group(Guid Id, string Name, bool IsInvite, IReadOnlyList<string> Members, IReadOnlyList<string> Invited);

public sealed record GroupList(IReadOnlyList<Group> Groups);

public sealed record TradeRequest(Guid OfferedPokemonId, Guid RequestedPokemonId);

public sealed record ChallengeRequest(string Opponent, IReadOnlyList<Guid> PokemonIds);

public sealed record TeamRequest(IReadOnlyList<Guid> PokemonIds);

public sealed record ActionRequest(int Turn, string Action);

public sealed record TravelRequest(string Region);
