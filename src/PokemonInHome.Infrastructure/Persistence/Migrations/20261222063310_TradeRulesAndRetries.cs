using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PokemonInHome.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261222063310_TradeRulesAndRetries : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "ix_trade_offers_offered_pokemon_id",
            table: "trade_offers");

        migrationBuilder.DropIndex(
            name: "ix_owned_pokemon_owner_id_caught_at",
            table: "owned_pokemon");

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "next_attempt_at",
            table: "outbox_messages",
            type: "timestamp with time zone",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "ix_trade_offers_offered_pokemon_id_requested_pokemon_id",
            table: "trade_offers",
            columns: new[] { "offered_pokemon_id", "requested_pokemon_id" },
            unique: true,
            filter: "state = 'Open'");

        migrationBuilder.CreateIndex(
            name: "ix_owned_pokemon_owner_id_caught_at_id",
            table: "owned_pokemon",
            columns: new[] { "owner_id", "caught_at", "id" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "ix_trade_offers_offered_pokemon_id_requested_pokemon_id",
            table: "trade_offers");

        migrationBuilder.DropIndex(
            name: "ix_owned_pokemon_owner_id_caught_at_id",
            table: "owned_pokemon");

        migrationBuilder.DropColumn(
            name: "next_attempt_at",
            table: "outbox_messages");

        migrationBuilder.CreateIndex(
            name: "ix_trade_offers_offered_pokemon_id",
            table: "trade_offers",
            column: "offered_pokemon_id",
            filter: "state = 'Open'");

        migrationBuilder.CreateIndex(
            name: "ix_owned_pokemon_owner_id_caught_at",
            table: "owned_pokemon",
            columns: new[] { "owner_id", "caught_at" });
    }
}
