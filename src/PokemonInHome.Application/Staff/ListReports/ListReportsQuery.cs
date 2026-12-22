using PokemonInHome.Application.Abstractions.Messaging;

namespace PokemonInHome.Application.Staff.ListReports;

public sealed record ListReportsQuery : IQuery<ReportResponse[]>;
