using PokemonInHome.Application.Abstractions.Messaging;

namespace PokemonInHome.Application.Passport.GetPassport;

public sealed record GetPassportQuery : IQuery<PassportResponse>;
