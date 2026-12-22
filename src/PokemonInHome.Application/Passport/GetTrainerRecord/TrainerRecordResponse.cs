namespace PokemonInHome.Application.Passport.GetTrainerRecord;

/// <summary>What the trainer did since the first day. The three numbers of catches also count the Pokémon that live somewhere else now.</summary>
public sealed record TrainerRecordResponse(DateTimeOffset Since, int Caught, int Shinies, int Legends, int Trades);
