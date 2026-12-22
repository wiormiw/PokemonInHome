using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Passport.ChangeLook;

public sealed record ChangeLookCommand(TrainerLook Look) : ICommand<Success>;
