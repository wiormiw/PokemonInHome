using PokemonInHome.Application.Abstractions.Messaging;

namespace PokemonInHome.Application.Passport.GetTrainerRecord;

public sealed record GetTrainerRecordQuery : IQuery<TrainerRecordResponse>;
