using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Chats.ReportMessage;

public sealed record ReportMessageCommand(Guid MessageId) : ICommand<Success>;
