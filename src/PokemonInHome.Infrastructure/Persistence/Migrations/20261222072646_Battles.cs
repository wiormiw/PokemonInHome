using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PokemonInHome.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261222072646_Battles : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "battles",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                challenger_id = table.Column<Guid>(type: "uuid", nullable: false),
                opponent_id = table.Column<Guid>(type: "uuid", nullable: false),
                state = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                turn = table.Column<int>(type: "integer", nullable: false),
                deadline = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                challenger_slot = table.Column<int>(type: "integer", nullable: false),
                opponent_slot = table.Column<int>(type: "integer", nullable: false),
                challenger_action = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                opponent_action = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                winner_id = table.Column<Guid>(type: "uuid", nullable: true),
                last_turn = table.Column<string>(type: "jsonb", nullable: false),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_battles", x => x.id);
                table.ForeignKey(
                    name: "fk_battles_players_challenger_id",
                    column: x => x.challenger_id,
                    principalTable: "players",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_battles_players_opponent_id",
                    column: x => x.opponent_id,
                    principalTable: "players",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "battle_fighters",
            columns: table => new
            {
                battle_id = table.Column<Guid>(type: "uuid", nullable: false),
                is_challenger = table.Column<bool>(type: "boolean", nullable: false),
                slot = table.Column<int>(type: "integer", nullable: false),
                pokemon_id = table.Column<Guid>(type: "uuid", nullable: false),
                species_id = table.Column<int>(type: "integer", nullable: false),
                type1 = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                type2 = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                max_hp = table.Column<int>(type: "integer", nullable: false),
                attack = table.Column<int>(type: "integer", nullable: false),
                defense = table.Column<int>(type: "integer", nullable: false),
                special_attack = table.Column<int>(type: "integer", nullable: false),
                special_defense = table.Column<int>(type: "integer", nullable: false),
                speed = table.Column<int>(type: "integer", nullable: false),
                hp = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_battle_fighters", x => new { x.battle_id, x.is_challenger, x.slot });
                table.ForeignKey(
                    name: "fk_battle_fighters_battles_battle_id",
                    column: x => x.battle_id,
                    principalTable: "battles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_battle_fighters_owned_pokemon_pokemon_id",
                    column: x => x.pokemon_id,
                    principalTable: "owned_pokemon",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "ix_battle_fighters_pokemon_id",
            table: "battle_fighters",
            column: "pokemon_id");

        migrationBuilder.CreateIndex(
            name: "ix_battles_challenger_id_created_at",
            table: "battles",
            columns: new[] { "challenger_id", "created_at" });

        migrationBuilder.CreateIndex(
            name: "ix_battles_deadline",
            table: "battles",
            column: "deadline",
            filter: "state IN ('Pending', 'Active')");

        migrationBuilder.CreateIndex(
            name: "ix_battles_one_challenge",
            table: "battles",
            column: "challenger_id",
            unique: true,
            filter: "state = 'Pending'");

        migrationBuilder.CreateIndex(
            name: "ix_battles_opponent_id_created_at",
            table: "battles",
            columns: new[] { "opponent_id", "created_at" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "battle_fighters");

        migrationBuilder.DropTable(
            name: "battles");
    }
}
