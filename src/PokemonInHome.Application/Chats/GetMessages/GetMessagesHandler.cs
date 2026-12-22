using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Common.Paging;
using PokemonInHome.Application.Friends;
using PokemonInHome.Domain.Chats;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Chats.GetMessages;

/// <summary>The last 30 days of a chat, newest first, without the words of blocked trainers.</summary>
internal sealed class GetMessagesHandler(DbContext db, ICurrentUser user, ChatDoor door, TimeProvider clock) : IQueryHandler<GetMessagesQuery, PagedResponse<MessageResponse>>
{
    public async Task<Result<PagedResponse<MessageResponse>>> Handle(GetMessagesQuery query, CancellationToken cancellationToken)
    {
        var opened = await door.OpenAsync(query.Chat, cancellationToken);
        if (opened is Error closed) return closed;
        var chat = (OpenChat)opened.Value!;

        var oldest = clock.GetUtcNow() - ChatMessage.Age;
        var messages = db.Set<ChatMessage>().Where(message => message.CreatedAt > oldest);
        if (chat.Group is { Id: var group })
        {
            var blocked = db.BlocksOf(user.Id);
            messages = messages.Where(message => message.GroupId == group && !blocked.Any(block => block.BlockedId == message.SenderId));
        }
        else
        {
            var friend = chat.Friend!.Value;
            messages = messages.Where(message => (message.SenderId == user.Id && message.RecipientId == friend) || (message.SenderId == friend && message.RecipientId == user.Id));
        }
        var page = messages.OrderByDescending(message => message.Id).Skip((query.Page - 1) * query.PageSize).Take(query.PageSize);
        var items = await (
            from message in page
            join sender in db.Set<Player>() on message.SenderId equals sender.Id
            join pokemon in db.Set<OwnedPokemon>() on message.PokemonId equals (OwnedPokemonId?)pokemon.Id into shown
            from pokemon in shown.DefaultIfEmpty()
            join trainer in db.Set<Player>() on pokemon.OriginalTrainerId equals trainer.Id into trainers
            from trainer in trainers.DefaultIfEmpty()
            orderby message.Id descending
            select new { Message = message, From = sender.Name, Pokemon = pokemon, Trainer = trainer == null ? null : trainer.Name }).AsNoTracking().ToListAsync(cancellationToken);
        return new PagedResponse<MessageResponse>(
            [.. items.Select(one => new MessageResponse(
                one.Message.Id.Value, one.From.Value, one.Message.Text,
                one.Pokemon is { } pokemon
                    ? new ShownPokemonResponse(pokemon.Id.Value, pokemon.SpeciesId.Value, pokemon.Nickname?.Value, pokemon.Level, pokemon.IsShiny, one.Trainer!.Value)
                    : null,
                one.Message.CreatedAt))],
            query.Page, query.PageSize, TotalCount: null);
    }
}
