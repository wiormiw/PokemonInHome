using PokemonInHome.Application.Abstractions.Messaging;

namespace PokemonInHome.Application.Sightings.GetImport;

public sealed record GetImportQuery(Guid ImportId) : IQuery<ImportResponse>;
