using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PokemonInHome.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261222115252_Chats : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "chat_groups",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                members = table.Column<Guid[]>(type: "uuid[]", nullable: false),
                invited = table.Column<Guid[]>(type: "uuid[]", nullable: false),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_chat_groups", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "player_blocks",
            columns: table => new
            {
                player_id = table.Column<Guid>(type: "uuid", nullable: false),
                blocked_id = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_player_blocks", x => new { x.player_id, x.blocked_id });
                table.ForeignKey(
                    name: "fk_player_blocks_players_blocked_id",
                    column: x => x.blocked_id,
                    principalTable: "players",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_player_blocks_players_player_id",
                    column: x => x.player_id,
                    principalTable: "players",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "chat_messages",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                sender_id = table.Column<Guid>(type: "uuid", nullable: false),
                recipient_id = table.Column<Guid>(type: "uuid", nullable: true),
                group_id = table.Column<Guid>(type: "uuid", nullable: true),
                text = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                pokemon_id = table.Column<Guid>(type: "uuid", nullable: true),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_chat_messages", x => x.id);
                table.ForeignKey(
                    name: "fk_chat_messages_chat_groups_group_id",
                    column: x => x.group_id,
                    principalTable: "chat_groups",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_chat_messages_owned_pokemon_pokemon_id",
                    column: x => x.pokemon_id,
                    principalTable: "owned_pokemon",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "fk_chat_messages_players_recipient_id",
                    column: x => x.recipient_id,
                    principalTable: "players",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "fk_chat_messages_players_sender_id",
                    column: x => x.sender_id,
                    principalTable: "players",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "message_reports",
            columns: table => new
            {
                message_id = table.Column<Guid>(type: "uuid", nullable: false),
                reporter_id = table.Column<Guid>(type: "uuid", nullable: false),
                at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_message_reports", x => new { x.message_id, x.reporter_id });
                table.ForeignKey(
                    name: "fk_message_reports_chat_messages_message_id",
                    column: x => x.message_id,
                    principalTable: "chat_messages",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_message_reports_players_reporter_id",
                    column: x => x.reporter_id,
                    principalTable: "players",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "ix_chat_groups_invited",
            table: "chat_groups",
            column: "invited")
            .Annotation("Npgsql:IndexMethod", "gin");

        migrationBuilder.CreateIndex(
            name: "ix_chat_groups_members",
            table: "chat_groups",
            column: "members")
            .Annotation("Npgsql:IndexMethod", "gin");

        migrationBuilder.CreateIndex(
            name: "ix_chat_messages_group_id_id",
            table: "chat_messages",
            columns: new[] { "group_id", "id" });

        migrationBuilder.CreateIndex(
            name: "ix_chat_messages_pokemon_id",
            table: "chat_messages",
            column: "pokemon_id");

        migrationBuilder.CreateIndex(
            name: "ix_chat_messages_recipient_id",
            table: "chat_messages",
            column: "recipient_id");

        migrationBuilder.CreateIndex(
            name: "ix_chat_messages_sender_id_created_at",
            table: "chat_messages",
            columns: new[] { "sender_id", "created_at" });

        migrationBuilder.CreateIndex(
            name: "ix_chat_messages_sender_id_recipient_id_id",
            table: "chat_messages",
            columns: new[] { "sender_id", "recipient_id", "id" });

        migrationBuilder.CreateIndex(
            name: "ix_message_reports_reporter_id",
            table: "message_reports",
            column: "reporter_id");

        migrationBuilder.CreateIndex(
            name: "ix_player_blocks_blocked_id",
            table: "player_blocks",
            column: "blocked_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "message_reports");

        migrationBuilder.DropTable(
            name: "player_blocks");

        migrationBuilder.DropTable(
            name: "chat_messages");

        migrationBuilder.DropTable(
            name: "chat_groups");
    }
}
