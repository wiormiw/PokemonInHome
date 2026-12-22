using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PokemonInHome.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261222071628_Sightings : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "sighting_counts",
            columns: table => new
            {
                species_id = table.Column<int>(type: "integer", nullable: false),
                count = table.Column<long>(type: "bigint", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_sighting_counts", x => x.species_id);
            });

        migrationBuilder.CreateTable(
            name: "sighting_imports",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                uploader_id = table.Column<Guid>(type: "uuid", nullable: false),
                hash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                state = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                size = table.Column<long>(type: "bigint", nullable: false),
                position = table.Column<long>(type: "bigint", nullable: false),
                rows = table.Column<long>(type: "bigint", nullable: false),
                rejected = table.Column<long>(type: "bigint", nullable: false),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_sighting_imports", x => x.id);
                table.ForeignKey(
                    name: "fk_sighting_imports_players_uploader_id",
                    column: x => x.uploader_id,
                    principalTable: "players",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "sightings",
            columns: table => new
            {
                import_id = table.Column<Guid>(type: "uuid", nullable: false),
                row = table.Column<long>(type: "bigint", nullable: false),
                species_id = table.Column<int>(type: "integer", nullable: false),
                latitude = table.Column<double>(type: "double precision", nullable: false),
                longitude = table.Column<double>(type: "double precision", nullable: false),
                seen_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_sightings", x => new { x.import_id, x.row });
            });

        migrationBuilder.CreateIndex(
            name: "ix_sighting_imports_created_at",
            table: "sighting_imports",
            column: "created_at",
            filter: "state = 'Running'");

        migrationBuilder.CreateIndex(
            name: "ix_sighting_imports_hash",
            table: "sighting_imports",
            column: "hash",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_sighting_imports_uploader_id",
            table: "sighting_imports",
            column: "uploader_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "sighting_counts");

        migrationBuilder.DropTable(
            name: "sighting_imports");

        migrationBuilder.DropTable(
            name: "sightings");
    }
}
