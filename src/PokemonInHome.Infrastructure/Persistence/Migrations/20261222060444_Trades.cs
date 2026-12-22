using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PokemonInHome.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261222060444_Trades : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "trade_offers",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                proposer_id = table.Column<Guid>(type: "uuid", nullable: false),
                recipient_id = table.Column<Guid>(type: "uuid", nullable: false),
                offered_pokemon_id = table.Column<Guid>(type: "uuid", nullable: false),
                requested_pokemon_id = table.Column<Guid>(type: "uuid", nullable: false),
                state = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_trade_offers", x => x.id);
                table.ForeignKey(
                    name: "fk_trade_offers_owned_pokemon_offered_pokemon_id",
                    column: x => x.offered_pokemon_id,
                    principalTable: "owned_pokemon",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_trade_offers_owned_pokemon_requested_pokemon_id",
                    column: x => x.requested_pokemon_id,
                    principalTable: "owned_pokemon",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_trade_offers_players_proposer_id",
                    column: x => x.proposer_id,
                    principalTable: "players",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_trade_offers_players_recipient_id",
                    column: x => x.recipient_id,
                    principalTable: "players",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "ix_trade_offers_offered_pokemon_id",
            table: "trade_offers",
            column: "offered_pokemon_id",
            filter: "state = 'Open'");

        migrationBuilder.CreateIndex(
            name: "ix_trade_offers_proposer_id",
            table: "trade_offers",
            column: "proposer_id");

        migrationBuilder.CreateIndex(
            name: "ix_trade_offers_recipient_id",
            table: "trade_offers",
            column: "recipient_id");

        migrationBuilder.CreateIndex(
            name: "ix_trade_offers_requested_pokemon_id",
            table: "trade_offers",
            column: "requested_pokemon_id",
            filter: "state = 'Open'");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "trade_offers");
    }
}
