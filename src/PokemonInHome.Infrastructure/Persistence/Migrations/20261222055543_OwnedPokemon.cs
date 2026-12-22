using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PokemonInHome.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261222055543_OwnedPokemon : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "caught_pokemon_id",
            table: "encounters",
            type: "uuid",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "owned_pokemon",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                owner_id = table.Column<Guid>(type: "uuid", nullable: false),
                original_trainer_id = table.Column<Guid>(type: "uuid", nullable: false),
                species_id = table.Column<int>(type: "integer", nullable: false),
                level = table.Column<int>(type: "integer", nullable: false),
                nickname = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                caught_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ivs_attack = table.Column<int>(type: "integer", nullable: false),
                ivs_defense = table.Column<int>(type: "integer", nullable: false),
                ivs_hp = table.Column<int>(type: "integer", nullable: false),
                ivs_special_attack = table.Column<int>(type: "integer", nullable: false),
                ivs_special_defense = table.Column<int>(type: "integer", nullable: false),
                ivs_speed = table.Column<int>(type: "integer", nullable: false),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_owned_pokemon", x => x.id);
                table.ForeignKey(
                    name: "fk_owned_pokemon_players_original_trainer_id",
                    column: x => x.original_trainer_id,
                    principalTable: "players",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_owned_pokemon_players_owner_id",
                    column: x => x.owner_id,
                    principalTable: "players",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_owned_pokemon_species_species_id",
                    column: x => x.species_id,
                    principalTable: "species",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "ix_owned_pokemon_original_trainer_id",
            table: "owned_pokemon",
            column: "original_trainer_id");

        migrationBuilder.CreateIndex(
            name: "ix_owned_pokemon_owner_id_caught_at",
            table: "owned_pokemon",
            columns: new[] { "owner_id", "caught_at" });

        migrationBuilder.CreateIndex(
            name: "ix_owned_pokemon_species_id",
            table: "owned_pokemon",
            column: "species_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "owned_pokemon");

        migrationBuilder.DropColumn(
            name: "caught_pokemon_id",
            table: "encounters");
    }
}
