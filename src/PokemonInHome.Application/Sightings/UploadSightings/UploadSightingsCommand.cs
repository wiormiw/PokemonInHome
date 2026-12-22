using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Common;

namespace PokemonInHome.Application.Sightings.UploadSightings;

public sealed record UploadSightingsCommand(Stream Content) : ICommand<IdResponse>;
