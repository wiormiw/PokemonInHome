using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PokemonInHome.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261222073302_SightingFileKey : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "file_key",
            table: "sighting_imports",
            type: "uuid",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "file_key",
            table: "sighting_imports");
    }
}
