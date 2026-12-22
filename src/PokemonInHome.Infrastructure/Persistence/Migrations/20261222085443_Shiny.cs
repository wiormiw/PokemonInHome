using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PokemonInHome.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261222085443_Shiny : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "has_shiny",
            table: "pokedex_entries",
            type: "boolean",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<bool>(
            name: "is_shiny",
            table: "owned_pokemon",
            type: "boolean",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<bool>(
            name: "is_other_shiny",
            table: "feed_posts",
            type: "boolean",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<bool>(
            name: "is_shiny",
            table: "feed_posts",
            type: "boolean",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<bool>(
            name: "is_shiny",
            table: "encounters",
            type: "boolean",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<bool>(
            name: "is_shiny",
            table: "battle_fighters",
            type: "boolean",
            nullable: false,
            defaultValue: false);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "has_shiny",
            table: "pokedex_entries");

        migrationBuilder.DropColumn(
            name: "is_shiny",
            table: "owned_pokemon");

        migrationBuilder.DropColumn(
            name: "is_other_shiny",
            table: "feed_posts");

        migrationBuilder.DropColumn(
            name: "is_shiny",
            table: "feed_posts");

        migrationBuilder.DropColumn(
            name: "is_shiny",
            table: "encounters");

        migrationBuilder.DropColumn(
            name: "is_shiny",
            table: "battle_fighters");
    }
}
