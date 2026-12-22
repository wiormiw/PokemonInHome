using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.TodoLists;

namespace PokemonInHome.Application.TodoLists.CreateTodoList;

internal sealed partial class CreateTodoListHandler(ITodoListRepository lists, ICurrentUser user, ILogger<CreateTodoListHandler> logger)
    : ICommandHandler<CreateTodoListCommand, IdResponse>
{
    public Task<Result<IdResponse>> Handle(CreateTodoListCommand command, CancellationToken cancellationToken) =>
        Task.FromResult<Result<IdResponse>>(Title.Create(command.Title) switch
        {
            Title title => Create(title),
            Error error => error,
        });

    private IdResponse Create(Title title)
    {
        var list = TodoList.Create(user.Id, title);
        lists.Add(list);
        Log.Created(logger, list.Id.Value);
        return new IdResponse(list.Id.Value);
    }

    private static partial class Log
    {
        [LoggerMessage(EventId = 1000, Level = LogLevel.Information, Message = "Created todo list {ListId}")]
        public static partial void Created(ILogger logger, Guid listId);
    }
}
