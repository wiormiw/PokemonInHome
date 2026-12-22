using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Application.Passport.Travel;

public sealed record TravelCommand(Region Region) : ICommand<Success>;
