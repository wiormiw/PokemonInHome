using System.Text.Json;
using System.Text.Json.Serialization;

namespace PokemonInHome.Mobile;

/// <summary>Made at compile time, because the release build cuts away what only reflection would find.</summary>
[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(Passport))]
[JsonSerializable(typeof(List<Species>))]
[JsonSerializable(typeof(Pokedex))]
[JsonSerializable(typeof(Encounter))]
[JsonSerializable(typeof(ThrowResult))]
[JsonSerializable(typeof(Page<Owned>))]
[JsonSerializable(typeof(Page<Message>))]
[JsonSerializable(typeof(List<Friend>))]
[JsonSerializable(typeof(List<Gift>))]
[JsonSerializable(typeof(List<string>))]
[JsonSerializable(typeof(Trades))]
[JsonSerializable(typeof(BattleRecord))]
[JsonSerializable(typeof(Battle))]
[JsonSerializable(typeof(Session))]
[JsonSerializable(typeof(Tokens))]
[JsonSerializable(typeof(Problem))]
[JsonSerializable(typeof(LoginRequest))]
[JsonSerializable(typeof(RegisterRequest))]
[JsonSerializable(typeof(RefreshRequest))]
[JsonSerializable(typeof(DeleteAccountRequest))]
[JsonSerializable(typeof(EncounterRequest))]
[JsonSerializable(typeof(TrainerRequest))]
[JsonSerializable(typeof(NicknameRequest))]
[JsonSerializable(typeof(MessageRequest))]
[JsonSerializable(typeof(TradeRequest))]
[JsonSerializable(typeof(ChallengeRequest))]
[JsonSerializable(typeof(TeamRequest))]
[JsonSerializable(typeof(ActionRequest))]
[JsonSerializable(typeof(TravelRequest))]
public sealed partial class GameJson : JsonSerializerContext;
