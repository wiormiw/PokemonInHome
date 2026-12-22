using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PokemonInHome.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261222082323_FriendsAndFeed : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "feed_posts",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                kind = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                player_id = table.Column<Guid>(type: "uuid", nullable: false),
                other_player_id = table.Column<Guid>(type: "uuid", nullable: true),
                species_id = table.Column<int>(type: "integer", nullable: true),
                other_species_id = table.Column<int>(type: "integer", nullable: true),
                region = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_feed_posts", x => x.id);
                table.ForeignKey(
                    name: "fk_feed_posts_players_other_player_id",
                    column: x => x.other_player_id,
                    principalTable: "players",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "fk_feed_posts_players_player_id",
                    column: x => x.player_id,
                    principalTable: "players",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "friendships",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                first_id = table.Column<Guid>(type: "uuid", nullable: false),
                second_id = table.Column<Guid>(type: "uuid", nullable: false),
                asked_by_id = table.Column<Guid>(type: "uuid", nullable: false),
                accepted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_friendships", x => x.id);
                table.ForeignKey(
                    name: "fk_friendships_players_first_id",
                    column: x => x.first_id,
                    principalTable: "players",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_friendships_players_second_id",
                    column: x => x.second_id,
                    principalTable: "players",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "player_connections",
            columns: table => new
            {
                id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                player_id = table.Column<Guid>(type: "uuid", nullable: false),
                seen_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_player_connections", x => x.id);
                table.ForeignKey(
                    name: "fk_player_connections_players_player_id",
                    column: x => x.player_id,
                    principalTable: "players",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "ix_feed_posts_other_player_id_created_at",
            table: "feed_posts",
            columns: new[] { "other_player_id", "created_at" });

        migrationBuilder.CreateIndex(
            name: "ix_feed_posts_player_id_created_at",
            table: "feed_posts",
            columns: new[] { "player_id", "created_at" });

        migrationBuilder.CreateIndex(
            name: "ix_friendships_first_id_second_id",
            table: "friendships",
            columns: new[] { "first_id", "second_id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_friendships_second_id",
            table: "friendships",
            column: "second_id");

        migrationBuilder.CreateIndex(
            name: "ix_player_connections_player_id",
            table: "player_connections",
            column: "player_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "feed_posts");

        migrationBuilder.DropTable(
            name: "friendships");

        migrationBuilder.DropTable(
            name: "player_connections");
    }
}
