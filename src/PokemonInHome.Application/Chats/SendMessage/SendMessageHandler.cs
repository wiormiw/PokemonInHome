using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Common;
using PokemonInHome.Domain.Chats;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Chats.SendMessage;

internal sealed class SendMessageHandler(DbContext db, ICurrentUser user, ChatDoor door, TimeProvider clock) : ICommandHandler<SendMessageCommand, IdResponse>
{
    public async Task<Result<IdResponse>> Handle(SendMessageCommand command, CancellationToken cancellationToken)
    {
        var opened = await door.OpenAsync(command.Chat, cancellationToken);
        if (opened is Error closed) return closed;
        var chat = (OpenChat)opened.Value!;

        // shortcut: parallel requests can pass this limit by a few, add a lock on the player if that ever matters
        var minuteAgo = clock.GetUtcNow() - TimeSpan.FromMinutes(1);
        if (await db.Set<ChatMessage>().CountAsync(message => message.SenderId == user.Id && message.CreatedAt > minuteAgo, cancellationToken) >= ChatMessage.MaxPerMinute)
            return ChatErrors.TooFast;

        OwnedPokemonId? pokemon = command.PokemonId is { } id ? new OwnedPokemonId(id) : null;
        if (pokemon is { } shown && !await db.Set<OwnedPokemon>().AnyAsync(one => one.Id == shown && one.OwnerId == user.Id, cancellationToken))
            return OwnedPokemonErrors.NotFound(shown);

        var written = chat.Group is { } group
            ? ChatMessage.ToGroup(user.Id, group, command.Text, pokemon)
            : ChatMessage.ToFriend(user.Id, chat.Friend!.Value, command.Text, pokemon);
        if (written is Error error) return error;
        var message = (ChatMessage)written.Value!;
        db.Add(message);
        return new IdResponse(message.Id.Value);
    }
}
