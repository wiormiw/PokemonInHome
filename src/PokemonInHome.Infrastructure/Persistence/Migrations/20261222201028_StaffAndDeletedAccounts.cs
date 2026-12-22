using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PokemonInHome.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261222201028_StaffAndDeletedAccounts : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "role",
            table: "users",
            type: "character varying(10)",
            maxLength: 10,
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "suspended_until",
            table: "users",
            type: "timestamp with time zone",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "suspension_reason",
            table: "users",
            type: "character varying(200)",
            maxLength: 200,
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "left_at",
            table: "players",
            type: "timestamp with time zone",
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "closed_at",
            table: "message_reports",
            type: "timestamp with time zone",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "closed_by_id",
            table: "message_reports",
            type: "uuid",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "role",
            table: "users");

        migrationBuilder.DropColumn(
            name: "suspended_until",
            table: "users");

        migrationBuilder.DropColumn(
            name: "suspension_reason",
            table: "users");

        migrationBuilder.DropColumn(
            name: "left_at",
            table: "players");

        migrationBuilder.DropColumn(
            name: "closed_at",
            table: "message_reports");

        migrationBuilder.DropColumn(
            name: "closed_by_id",
            table: "message_reports");
    }
}
