using PokemonInHome.Application.Battles.AcceptBattle;
using PokemonInHome.Application.Battles.ChallengePlayer;
using PokemonInHome.Application.Battles.ChooseAction;
using PokemonInHome.Application.Battles.DeclineBattle;
using PokemonInHome.Application.Battles.ForfeitBattle;
using PokemonInHome.Application.Battles.GetBattle;
using PokemonInHome.Application.Battles.ListBattles;
using PokemonInHome.Application.Battles.OnBattleChanged;
using PokemonInHome.Application.Common;
using PokemonInHome.Application.Events;
using PokemonInHome.Application.Pipeline;
using PokemonInHome.Domain.Battles;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Battles;

internal static class BattlesFeature
{
    public static void AddServices(IServiceCollection services)
    {
        services.AddCommand<ChallengePlayerCommand, IdResponse, ChallengePlayerHandler>();
        services.AddCommand<AcceptBattleCommand, Success, AcceptBattleHandler>();
        services.AddCommand<DeclineBattleCommand, Success, DeclineBattleHandler>();
        services.AddCommand<ChooseActionCommand, Success, ChooseActionHandler>();
        services.AddCommand<ForfeitBattleCommand, Success, ForfeitBattleHandler>();
        services.AddQuery<GetBattleQuery, BattleResponse, GetBattleHandler>();
        services.AddQuery<ListBattlesQuery, BattlesResponse, ListBattlesHandler>();
        services.AddOutboxHandler<BattleChallenged, NotifyBattleHandler>();
        services.AddOutboxHandler<BattleChanged, NotifyBattleHandler>();
    }
}
