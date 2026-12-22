using PokemonInHome.Application.Staff.AddStaff;
using PokemonInHome.Application.Staff.CloseReport;
using PokemonInHome.Application.Staff.DeletePlayer;
using PokemonInHome.Application.Staff.EndSuspension;
using PokemonInHome.Application.Staff.GetOverview;
using PokemonInHome.Application.Staff.GetStaffMember;
using PokemonInHome.Application.Staff.ListPlayers;
using PokemonInHome.Application.Staff.ListReports;
using PokemonInHome.Application.Staff.ListStaff;
using PokemonInHome.Application.Staff.RemoveStaff;
using PokemonInHome.Application.Staff.SuspendPlayer;
using PokemonInHome.Application.Common;
using PokemonInHome.Application.Pipeline;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Staff;

/// <summary>Everything for the admin client. The endpoints ask for the permission, and the handlers check what depends on the request.</summary>
internal static class StaffFeature
{
    public static void AddServices(IServiceCollection services)
    {
        services.AddQuery<GetStaffMemberQuery, StaffMemberResponse, GetStaffMemberHandler>();
        services.AddQuery<GetOverviewQuery, OverviewResponse, GetOverviewHandler>();
        services.AddQuery<ListReportsQuery, ReportResponse[], ListReportsHandler>();
        services.AddCommand<CloseReportCommand, Success, CloseReportHandler>();
        services.AddQuery<ListPlayersQuery, PlayerRowResponse[], ListPlayersHandler>();
        services.AddValidator<SuspendPlayerCommand, SuspendPlayerCommandValidator>();
        services.AddCommand<SuspendPlayerCommand, Success, SuspendPlayerHandler>();
        services.AddCommand<EndSuspensionCommand, Success, EndSuspensionHandler>();
        services.AddCommand<DeletePlayerCommand, Success, DeletePlayerHandler>();
        services.AddQuery<ListStaffQuery, StaffResponse[], ListStaffHandler>();
        services.AddValidator<AddStaffCommand, AddStaffCommandValidator>();
        services.AddCommand<AddStaffCommand, IdResponse, AddStaffHandler>();
        services.AddCommand<RemoveStaffCommand, Success, RemoveStaffHandler>();
    }
}
