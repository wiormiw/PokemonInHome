using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PokemonInHome.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261222114451_CardCode : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "card_code",
            table: "owned_pokemon",
            type: "character varying(10)",
            maxLength: 10,
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "ix_owned_pokemon_card_code",
            table: "owned_pokemon",
            column: "card_code",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "ix_owned_pokemon_card_code",
            table: "owned_pokemon");

        migrationBuilder.DropColumn(
            name: "card_code",
            table: "owned_pokemon");
    }
}
