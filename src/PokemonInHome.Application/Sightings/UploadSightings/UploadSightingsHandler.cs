using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Common;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Sightings;

namespace PokemonInHome.Application.Sightings.UploadSightings;

internal sealed class UploadSightingsHandler(DbContext db, ICurrentUser user, ISightingFiles files) : ICommandHandler<UploadSightingsCommand, IdResponse>
{
    public async Task<Result<IdResponse>> Handle(UploadSightingsCommand command, CancellationToken cancellationToken)
    {
        await using var file = await files.ReceiveAsync(command.Content, cancellationToken);
        if (file.Size == 0) return ValidationError.For("body", "The file is empty.");

        var import = await db.Set<SightingImport>().SingleOrDefaultAsync(one => one.Hash == file.Hash, cancellationToken);
        if (import is null) db.Add(import = SightingImport.Start(user.Id, file.Size, file.Hash, file.Key));
        else if (import.UploaderId != user.Id) return SightingErrors.AlreadyImported;
        else if (import.Continue(file.Key) is Error refused) return refused;

        // Before the save, so the import never runs without its file. After a failed save the file stays, and a later start removes it.
        file.Keep();
        return new IdResponse(import.Id.Value);
    }
}
