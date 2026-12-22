using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Staff.CloseReport;

public sealed record CloseReportCommand(Guid MessageId) : ICommand<Success>;
