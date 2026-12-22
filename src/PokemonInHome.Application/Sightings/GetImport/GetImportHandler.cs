using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Sightings;

namespace PokemonInHome.Application.Sightings.GetImport;

internal sealed class GetImportHandler(DbContext db, ICurrentUser user) : IQueryHandler<GetImportQuery, ImportResponse>
{
    public async Task<Result<ImportResponse>> Handle(GetImportQuery query, CancellationToken cancellationToken)
    {
        var id = new SightingImportId(query.ImportId);
        return await db.Set<SightingImport>()
            .Where(import => import.Id == id && import.UploaderId == user.Id)
            .Select(import => new ImportResponse(
                import.Id.Value, import.State.ToString(), (int)(import.Position * 100 / import.Size), import.Rows, import.Rejected))
            .SingleOrDefaultAsync(cancellationToken) is { } response ? response : SightingErrors.NotFound(id);
    }
}
