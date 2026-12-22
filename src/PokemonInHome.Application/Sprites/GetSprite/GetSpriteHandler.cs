using System.Text.RegularExpressions;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Application.Sprites.GetSprite;

internal sealed partial class GetSpriteHandler(ISpriteFiles files) : IQueryHandler<GetSpriteQuery, byte[]>
{
    public async Task<Result<byte[]>> Handle(GetSpriteQuery query, CancellationToken cancellationToken) =>
        KnownName().IsMatch(query.Name) && await files.ReadAsync(query.Name, cancellationToken) is { } picture
            ? picture
            : SpriteErrors.NotFound;

    /// <summary>Everybody can ask, and the name goes into the storage and into an address. So only the pictures of the game pass: species 1 to 649.</summary>
    [GeneratedRegex(@"\A(?:animated/(?:back/)?(?:shiny/)?(?<id>[1-9][0-9]?|[1-5][0-9]{2}|6[0-4][0-9])\.gif|(?:back/)?(?:shiny/)?(?<id>[1-9][0-9]?|[1-5][0-9]{2}|6[0-4][0-9])\.png)\z", RegexOptions.CultureInvariant)]
    private static partial Regex KnownName();
}
