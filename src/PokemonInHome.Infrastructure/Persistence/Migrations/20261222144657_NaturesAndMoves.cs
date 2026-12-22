using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PokemonInHome.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261222144657_NaturesAndMoves : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string[]>(
            name: "moves",
            table: "owned_pokemon",
            type: "text[]",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "nature",
            table: "owned_pokemon",
            type: "character varying(10)",
            maxLength: 10,
            nullable: false,
            defaultValue: "Hardy");

        migrationBuilder.AddColumn<string>(
            name: "nature",
            table: "encounters",
            type: "character varying(10)",
            maxLength: 10,
            nullable: false,
            defaultValue: "Hardy");

        migrationBuilder.AddColumn<int>(
            name: "heals_left",
            table: "battle_fighters",
            type: "integer",
            nullable: false,
            defaultValue: 2);

        migrationBuilder.AddColumn<bool>(
            name: "is_slowed",
            table: "battle_fighters",
            type: "boolean",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<string[]>(
            name: "moves",
            table: "battle_fighters",
            type: "text[]",
            nullable: false,
            defaultValue: new string[0]);

        // Each one that was caught before gets its own nature.
        migrationBuilder.Sql("""
            UPDATE owned_pokemon SET nature = (ARRAY[
                'Hardy', 'Lonely', 'Brave', 'Adamant', 'Naughty', 'Bold', 'Docile', 'Relaxed', 'Impish', 'Lax', 'Timid', 'Hasty', 'Serious',
                'Jolly', 'Naive', 'Modest', 'Mild', 'Quiet', 'Bashful', 'Rash', 'Calm', 'Gentle', 'Sassy', 'Careful', 'Quirky'])[1 + floor(random() * 25)::int];
            """);

        // A battle that runs now goes on with the attacks that everybody had.
        migrationBuilder.Sql("UPDATE battle_fighters SET moves = ARRAY['Quick', 'Primary', CASE WHEN type2 IS NULL THEN 'Heavy' ELSE 'Secondary' END];");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "moves",
            table: "owned_pokemon");

        migrationBuilder.DropColumn(
            name: "nature",
            table: "owned_pokemon");

        migrationBuilder.DropColumn(
            name: "nature",
            table: "encounters");

        migrationBuilder.DropColumn(
            name: "heals_left",
            table: "battle_fighters");

        migrationBuilder.DropColumn(
            name: "is_slowed",
            table: "battle_fighters");

        migrationBuilder.DropColumn(
            name: "moves",
            table: "battle_fighters");
    }
}
