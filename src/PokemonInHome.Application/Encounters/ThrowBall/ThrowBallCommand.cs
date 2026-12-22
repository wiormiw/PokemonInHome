using PokemonInHome.Application.Abstractions.Messaging;

namespace PokemonInHome.Application.Encounters.ThrowBall;

public sealed record ThrowBallCommand(Guid EncounterId) : ICommand<ThrowResponse>;
