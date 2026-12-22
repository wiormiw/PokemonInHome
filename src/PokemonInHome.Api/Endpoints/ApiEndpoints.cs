using PokemonInHome.Api.Endpoints.Admin;
using PokemonInHome.Api.Endpoints.Auth;
using PokemonInHome.Api.Endpoints.Battles;
using PokemonInHome.Api.Endpoints.Cards;
using PokemonInHome.Api.Endpoints.Chats;
using PokemonInHome.Api.Endpoints.Encounters;
using PokemonInHome.Api.Endpoints.Feed;
using PokemonInHome.Api.Endpoints.Friends;
using PokemonInHome.Api.Endpoints.Passport;
using PokemonInHome.Api.Endpoints.Pokedex;
using PokemonInHome.Api.Endpoints.Pokemon;
using PokemonInHome.Api.Endpoints.Sightings;
using PokemonInHome.Api.Endpoints.Species;
using PokemonInHome.Api.Endpoints.Sprites;
using PokemonInHome.Api.Endpoints.Trades;

namespace PokemonInHome.Api.Endpoints;

/// <summary>All HTTP endpoints under <c>/api</c>, in a list that you write by hand. A new endpoint needs one line here.</summary>
internal static class ApiEndpoints
{
    public static IEndpointRouteBuilder MapApiEndpoints(this IEndpointRouteBuilder app)
    {
        var api = app.MapGroup("/api");

        var auth = api.MapGroup("/auth").WithTags("Accounts");
        RegisterEndpoint.Map(auth);
        LoginEndpoint.Map(auth);
        RefreshEndpoint.Map(auth);
        LogoutEndpoint.Map(auth);
        GetMeEndpoint.Map(auth);
        GetAccountEndpoint.Map(auth);
        DeleteAccountEndpoint.Map(auth);
        ChangePasswordEndpoint.Map(auth);
        AskPasswordResetEndpoint.Map(auth);
        ResetPasswordEndpoint.Map(auth);
        AskEmailConfirmationEndpoint.Map(auth);
        ConfirmEmailEndpoint.Map(auth);

        ListSpeciesEndpoint.Map(api);
        GetSpriteEndpoint.Map(api);

        var encounters = api.MapGroup("/encounters").WithTags("Encounters");
        StartEncounterEndpoint.Map(encounters);
        MeetLegendEndpoint.Map(encounters);
        GetLegendEndpoint.Map(encounters);
        GetActiveEncounterEndpoint.Map(encounters);
        ThrowBallEndpoint.Map(encounters);

        var pokemon = api.MapGroup("/pokemon").WithTags("Pokemon");
        ListMyPokemonEndpoint.Map(pokemon);
        RenamePokemonEndpoint.Map(pokemon);
        LearnMovesEndpoint.Map(pokemon);
        ReleasePokemonEndpoint.Map(pokemon);
        GiftPokemonEndpoint.Map(pokemon);
        ListGiftsEndpoint.Map(api);
        MakeCardEndpoint.Map(pokemon);
        GetCardEndpoint.Map(api);
        ListPlayerPokemonEndpoint.Map(api);
        GetPokedexEndpoint.Map(api);

        var passport = api.MapGroup("/passport").WithTags("Passport");
        GetPassportEndpoint.Map(passport);
        GetTrainerRecordEndpoint.Map(passport);
        TravelEndpoint.Map(passport);
        ChangeLookEndpoint.Map(passport);

        var friends = api.MapGroup("/friends").WithTags("Friends");
        ListFriendsEndpoint.Map(friends);
        AskFriendEndpoint.Map(friends);
        RemoveFriendEndpoint.Map(friends);
        GetFeedEndpoint.Map(api);

        var blocks = api.MapGroup("/blocks").WithTags("Friends");
        ListBlocksEndpoint.Map(blocks);
        BlockPlayerEndpoint.Map(blocks);
        UnblockPlayerEndpoint.Map(blocks);

        var chats = api.MapGroup("").WithTags("Chats");
        ListChatsEndpoint.Map(chats);
        GetFriendMessagesEndpoint.Map(chats);
        SendToFriendEndpoint.Map(chats);
        ReportMessageEndpoint.Map(chats);
        StartGroupEndpoint.Map(chats);
        InviteToGroupEndpoint.Map(chats);
        JoinGroupEndpoint.Map(chats);
        RemoveFromGroupEndpoint.Map(chats);
        GetGroupMessagesEndpoint.Map(chats);
        SendToGroupEndpoint.Map(chats);

        var trades = api.MapGroup("/trades").WithTags("Trades");
        ListTradesEndpoint.Map(trades);
        OfferTradeEndpoint.Map(trades);
        AcceptTradeEndpoint.Map(trades);
        RejectTradeEndpoint.Map(trades);
        CancelTradeEndpoint.Map(trades);

        var sightings = api.MapGroup("/sightings").WithTags("Sightings");
        GetStatisticsEndpoint.Map(sightings);
        UploadSightingsEndpoint.Map(sightings);
        GetImportEndpoint.Map(sightings);

        var battles = api.MapGroup("/battles").WithTags("Battles");
        ListBattlesEndpoint.Map(battles);
        ChallengePlayerEndpoint.Map(battles);
        GetBattleEndpoint.Map(battles);
        AcceptBattleEndpoint.Map(battles);
        DeclineBattleEndpoint.Map(battles);
        ChooseActionEndpoint.Map(battles);
        ForfeitBattleEndpoint.Map(battles);

        // Only for the staff, with one permission for each endpoint.
        var admin = api.MapGroup("/admin").WithTags("Admin");
        GetStaffMemberEndpoint.Map(admin);
        GetOverviewEndpoint.Map(admin);
        ListReportsEndpoint.Map(admin);
        CloseReportEndpoint.Map(admin);
        ListPlayersEndpoint.Map(admin);
        SuspendPlayerEndpoint.Map(admin);
        EndSuspensionEndpoint.Map(admin);
        DeletePlayerEndpoint.Map(admin);
        ListStaffEndpoint.Map(admin);
        AddStaffEndpoint.Map(admin);
        RemoveStaffEndpoint.Map(admin);

        return app;
    }
}
