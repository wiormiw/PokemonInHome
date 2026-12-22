using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PokemonInHome.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261222071056_ReleasedPokemon : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<Guid>(
            name: "owner_id",
            table: "owned_pokemon",
            type: "uuid",
            nullable: true,
            oldClrType: typeof(Guid),
            oldType: "uuid");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<Guid>(
            name: "owner_id",
            table: "owned_pokemon",
            type: "uuid",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
            oldClrType: typeof(Guid),
            oldType: "uuid",
            oldNullable: true);
    }
}
