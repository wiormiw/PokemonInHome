using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Encounters.GetLegend;

internal sealed class GetLegendHandler(DbContext db, ICurrentUser user, LegendWatch legends) : IQueryHandler<GetLegendQuery, LegendResponse>
{
    public async Task<Result<LegendResponse>> Handle(GetLegendQuery query, CancellationToken cancellationToken)
    {
        var region = await db.Set<Player>().Where(player => player.Id == user.Id).Select(player => player.Region).SingleAsync(cancellationToken);
        return new LegendResponse(await legends.NearAsync(user.Id, region, cancellationToken) is not []);
    }
}
