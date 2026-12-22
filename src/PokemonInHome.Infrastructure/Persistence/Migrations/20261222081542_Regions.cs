using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PokemonInHome.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261222081542_Regions : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "place",
            table: "species",
            type: "character varying(10)",
            maxLength: 10,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "hometown",
            table: "players",
            type: "character varying(10)",
            maxLength: 10,
            nullable: false,
            defaultValue: "Kanto");

        migrationBuilder.AddColumn<string[]>(
            name: "open_regions",
            table: "players",
            type: "text[]",
            nullable: false,
            defaultValue: new[] { "Kanto" });

        migrationBuilder.AddColumn<string>(
            name: "region",
            table: "players",
            type: "character varying(10)",
            maxLength: 10,
            nullable: false,
            defaultValue: "Kanto");

        migrationBuilder.AddColumn<int>(
            name: "trainer_id",
            table: "players",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 1,
            column: "place",
            value: "Meadow");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 2,
            column: "place",
            value: "Meadow");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 3,
            column: "place",
            value: "Meadow");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 4,
            column: "place",
            value: "Mountain");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 5,
            column: "place",
            value: "Mountain");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 6,
            column: "place",
            value: "Mountain");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 7,
            column: "place",
            value: "Shore");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 8,
            column: "place",
            value: "Shore");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 9,
            column: "place",
            value: "Shore");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 10,
            column: "place",
            value: "Forest");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 11,
            column: "place",
            value: "Forest");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 12,
            column: "place",
            value: "Forest");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 13,
            column: "place",
            value: "Forest");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 14,
            column: "place",
            value: "Forest");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 15,
            column: "place",
            value: "Forest");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 16,
            column: "place",
            value: "Forest");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 17,
            column: "place",
            value: "Forest");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 18,
            column: "place",
            value: "Forest");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 19,
            column: "place",
            value: "Meadow");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 20,
            column: "place",
            value: "Meadow");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 21,
            column: "place",
            value: "Mountain");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 22,
            column: "place",
            value: "Mountain");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 23,
            column: "place",
            value: "Meadow");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 24,
            column: "place",
            value: "Meadow");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 25,
            column: "place",
            value: "Forest");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 26,
            column: "place",
            value: "Forest");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 27,
            column: "place",
            value: "Mountain");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 28,
            column: "place",
            value: "Mountain");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 29,
            column: "place",
            value: "Meadow");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 30,
            column: "place",
            value: "Meadow");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 31,
            column: "place",
            value: "Meadow");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 32,
            column: "place",
            value: "Meadow");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 33,
            column: "place",
            value: "Meadow");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 34,
            column: "place",
            value: "Meadow");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 35,
            column: "place",
            value: "Mountain");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 36,
            column: "place",
            value: "Mountain");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 37,
            column: "place",
            value: "Meadow");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 38,
            column: "place",
            value: "Meadow");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 39,
            column: "place",
            value: "Meadow");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 40,
            column: "place",
            value: "Meadow");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 41,
            column: "place",
            value: "Cave");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 42,
            column: "place",
            value: "Cave");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 43,
            column: "place",
            value: "Meadow");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 44,
            column: "place",
            value: "Meadow");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 45,
            column: "place",
            value: "Meadow");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 46,
            column: "place",
            value: "Forest");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 47,
            column: "place",
            value: "Forest");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 48,
            column: "place",
            value: "Forest");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 49,
            column: "place",
            value: "Forest");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 50,
            column: "place",
            value: "Cave");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 51,
            column: "place",
            value: "Cave");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 52,
            column: "place",
            value: "Town");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 53,
            column: "place",
            value: "Town");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 54,
            column: "place",
            value: "Shore");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 55,
            column: "place",
            value: "Shore");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 56,
            column: "place",
            value: "Mountain");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 57,
            column: "place",
            value: "Mountain");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 58,
            column: "place",
            value: "Meadow");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 59,
            column: "place",
            value: "Meadow");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 60,
            column: "place",
            value: "Shore");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 61,
            column: "place",
            value: "Shore");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 62,
            column: "place",
            value: "Shore");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 63,
            column: "place",
            value: "Town");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 64,
            column: "place",
            value: "Town");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 65,
            column: "place",
            value: "Town");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 66,
            column: "place",
            value: "Mountain");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 67,
            column: "place",
            value: "Mountain");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 68,
            column: "place",
            value: "Mountain");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 69,
            column: "place",
            value: "Forest");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 70,
            column: "place",
            value: "Forest");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 71,
            column: "place",
            value: "Forest");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 72,
            column: "place",
            value: "Sea");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 73,
            column: "place",
            value: "Sea");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 74,
            column: "place",
            value: "Mountain");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 75,
            column: "place",
            value: "Mountain");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 76,
            column: "place",
            value: "Mountain");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 77,
            column: "place",
            value: "Meadow");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 78,
            column: "place",
            value: "Meadow");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 79,
            column: "place",
            value: "Shore");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 80,
            column: "place",
            value: "Shore");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 81,
            column: "place",
            value: "Mountain");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 82,
            column: "place",
            value: "Mountain");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 83,
            column: "place",
            value: "Meadow");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 84,
            column: "place",
            value: "Meadow");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 85,
            column: "place",
            value: "Meadow");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 86,
            column: "place",
            value: "Sea");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 87,
            column: "place",
            value: "Sea");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 88,
            column: "place",
            value: "Town");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 89,
            column: "place",
            value: "Town");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 90,
            column: "place",
            value: "Sea");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 91,
            column: "place",
            value: "Sea");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 92,
            column: "place",
            value: "Cave");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 93,
            column: "place",
            value: "Cave");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 94,
            column: "place",
            value: "Cave");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 95,
            column: "place",
            value: "Cave");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 96,
            column: "place",
            value: "Meadow");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 97,
            column: "place",
            value: "Meadow");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 98,
            column: "place",
            value: "Shore");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 99,
            column: "place",
            value: "Shore");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 100,
            column: "place",
            value: "Town");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 101,
            column: "place",
            value: "Town");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 102,
            column: "place",
            value: "Forest");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 103,
            column: "place",
            value: "Forest");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 104,
            column: "place",
            value: "Mountain");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 105,
            column: "place",
            value: "Mountain");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 106,
            column: "place",
            value: "Town");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 107,
            column: "place",
            value: "Town");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 108,
            column: "place",
            value: "Meadow");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 109,
            column: "place",
            value: "Town");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 110,
            column: "place",
            value: "Town");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 111,
            column: "place",
            value: "Mountain");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 112,
            column: "place",
            value: "Mountain");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 113,
            column: "place",
            value: "Town");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 114,
            column: "place",
            value: "Meadow");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 115,
            column: "place",
            value: "Meadow");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 116,
            column: "place",
            value: "Sea");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 117,
            column: "place",
            value: "Sea");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 118,
            column: "place",
            value: "Shore");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 119,
            column: "place",
            value: "Shore");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 120,
            column: "place",
            value: "Sea");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 121,
            column: "place",
            value: "Sea");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 122,
            column: "place",
            value: "Town");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 123,
            column: "place",
            value: "Meadow");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 124,
            column: "place",
            value: "Town");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 125,
            column: "place",
            value: "Meadow");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 126,
            column: "place",
            value: "Mountain");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 127,
            column: "place",
            value: "Forest");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 128,
            column: "place",
            value: "Meadow");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 129,
            column: "place",
            value: "Shore");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 130,
            column: "place",
            value: "Shore");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 131,
            column: "place",
            value: "Sea");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 132,
            column: "place",
            value: "Town");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 133,
            column: "place",
            value: "Town");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 134,
            column: "place",
            value: "Town");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 135,
            column: "place",
            value: "Town");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 136,
            column: "place",
            value: "Town");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 137,
            column: "place",
            value: "Town");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 138,
            column: "place",
            value: "Sea");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 139,
            column: "place",
            value: "Sea");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 140,
            column: "place",
            value: "Sea");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 141,
            column: "place",
            value: "Sea");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 142,
            column: "place",
            value: "Mountain");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 143,
            column: "place",
            value: "Mountain");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 144,
            column: "place",
            value: null);

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 145,
            column: "place",
            value: null);

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 146,
            column: "place",
            value: null);

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 147,
            column: "place",
            value: "Shore");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 148,
            column: "place",
            value: "Shore");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 149,
            column: "place",
            value: "Shore");

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 150,
            column: "place",
            value: null);

        migrationBuilder.UpdateData(
            table: "species",
            keyColumn: "id",
            keyValue: 151,
            column: "place",
            value: null);

        migrationBuilder.InsertData(
            table: "species",
            columns: new[] { "id", "attack", "capture_rate", "defense", "hp", "name", "place", "special_attack", "special_defense", "speed", "type1", "type2" },
            values: new object[,]
            {
                { 152, 49, 45, 65, 45, "Chikorita", "Meadow", 49, 65, 45, "Grass", null },
                { 153, 62, 45, 80, 60, "Bayleef", "Meadow", 63, 80, 60, "Grass", null },
                { 154, 82, 45, 100, 80, "Meganium", "Meadow", 83, 100, 80, "Grass", null },
                { 155, 52, 45, 43, 39, "Cyndaquil", "Meadow", 60, 50, 65, "Fire", null },
                { 156, 64, 45, 58, 58, "Quilava", "Meadow", 80, 65, 80, "Fire", null },
                { 157, 84, 45, 78, 78, "Typhlosion", "Meadow", 109, 85, 100, "Fire", null },
                { 158, 65, 45, 64, 50, "Totodile", "Shore", 44, 48, 43, "Water", null },
                { 159, 80, 45, 80, 65, "Croconaw", "Shore", 59, 63, 58, "Water", null },
                { 160, 105, 45, 100, 85, "Feraligatr", "Shore", 79, 83, 78, "Water", null },
                { 161, 46, 255, 34, 35, "Sentret", "Meadow", 35, 45, 20, "Normal", null },
                { 162, 76, 90, 64, 85, "Furret", "Meadow", 45, 55, 90, "Normal", null },
                { 163, 30, 255, 30, 60, "Hoothoot", "Forest", 36, 56, 50, "Normal", "Flying" },
                { 164, 50, 90, 50, 100, "Noctowl", "Forest", 86, 96, 70, "Normal", "Flying" },
                { 165, 20, 255, 30, 40, "Ledyba", "Forest", 40, 80, 55, "Bug", "Flying" },
                { 166, 35, 90, 50, 55, "Ledian", "Forest", 55, 110, 85, "Bug", "Flying" },
                { 167, 60, 255, 40, 40, "Spinarak", "Forest", 40, 40, 30, "Bug", "Poison" },
                { 168, 90, 90, 70, 70, "Ariados", "Forest", 60, 70, 40, "Bug", "Poison" },
                { 169, 90, 90, 80, 85, "Crobat", "Cave", 70, 80, 130, "Poison", "Flying" },
                { 170, 38, 190, 38, 75, "Chinchou", "Sea", 56, 56, 67, "Water", "Electric" },
                { 171, 58, 75, 58, 125, "Lanturn", "Sea", 76, 76, 67, "Water", "Electric" },
                { 172, 40, 190, 15, 20, "Pichu", "Forest", 35, 35, 60, "Electric", null },
                { 173, 25, 150, 28, 50, "Cleffa", "Mountain", 45, 55, 15, "Fairy", null },
                { 174, 30, 170, 15, 90, "Igglybuff", "Meadow", 40, 20, 15, "Normal", "Fairy" },
                { 175, 20, 190, 65, 35, "Togepi", "Forest", 40, 65, 20, "Fairy", null },
                { 176, 40, 75, 85, 55, "Togetic", "Forest", 80, 105, 40, "Fairy", "Flying" },
                { 177, 50, 190, 45, 40, "Natu", "Forest", 70, 45, 70, "Psychic", "Flying" },
                { 178, 75, 75, 70, 65, "Xatu", "Forest", 95, 70, 95, "Psychic", "Flying" },
                { 179, 40, 235, 40, 55, "Mareep", "Meadow", 65, 45, 35, "Electric", null },
                { 180, 55, 120, 55, 70, "Flaaffy", "Meadow", 80, 60, 45, "Electric", null },
                { 181, 75, 45, 85, 90, "Ampharos", "Meadow", 115, 90, 55, "Electric", null },
                { 182, 80, 45, 95, 75, "Bellossom", "Meadow", 90, 100, 50, "Grass", null },
                { 183, 20, 190, 50, 70, "Marill", "Shore", 20, 50, 40, "Water", "Fairy" },
                { 184, 50, 75, 80, 100, "Azumarill", "Shore", 60, 80, 50, "Water", "Fairy" },
                { 185, 100, 65, 115, 70, "Sudowoodo", "Forest", 30, 65, 30, "Rock", null },
                { 186, 75, 45, 75, 90, "Politoed", "Shore", 90, 100, 70, "Water", null },
                { 187, 35, 255, 40, 35, "Hoppip", "Meadow", 35, 55, 50, "Grass", "Flying" },
                { 188, 45, 120, 50, 55, "Skiploom", "Meadow", 45, 65, 80, "Grass", "Flying" },
                { 189, 55, 45, 70, 75, "Jumpluff", "Meadow", 55, 95, 110, "Grass", "Flying" },
                { 190, 70, 45, 55, 55, "Aipom", "Forest", 40, 55, 85, "Normal", null },
                { 191, 30, 235, 30, 30, "Sunkern", "Meadow", 30, 30, 30, "Grass", null },
                { 192, 75, 120, 55, 75, "Sunflora", "Meadow", 105, 85, 30, "Grass", null },
                { 193, 65, 75, 45, 65, "Yanma", "Forest", 75, 45, 95, "Bug", "Flying" },
                { 194, 45, 255, 45, 55, "Wooper", "Shore", 25, 25, 15, "Water", "Ground" },
                { 195, 85, 90, 85, 95, "Quagsire", "Shore", 65, 65, 35, "Water", "Ground" },
                { 196, 65, 45, 60, 65, "Espeon", "Town", 130, 95, 110, "Psychic", null },
                { 197, 65, 45, 110, 95, "Umbreon", "Town", 60, 130, 65, "Dark", null },
                { 198, 85, 30, 42, 60, "Murkrow", "Forest", 85, 42, 91, "Dark", "Flying" },
                { 199, 75, 70, 80, 95, "Slowking", "Shore", 100, 110, 30, "Water", "Psychic" },
                { 200, 60, 45, 60, 60, "Misdreavus", "Cave", 85, 85, 85, "Ghost", null },
                { 201, 72, 225, 48, 48, "Unown", "Cave", 72, 48, 48, "Psychic", null },
                { 202, 33, 45, 58, 190, "Wobbuffet", "Cave", 33, 58, 33, "Psychic", null },
                { 203, 80, 60, 65, 70, "Girafarig", "Meadow", 90, 65, 85, "Normal", "Psychic" },
                { 204, 65, 190, 90, 50, "Pineco", "Forest", 35, 35, 15, "Bug", null },
                { 205, 90, 75, 140, 75, "Forretress", "Forest", 60, 60, 40, "Bug", "Steel" },
                { 206, 70, 190, 70, 100, "Dunsparce", "Cave", 65, 65, 45, "Normal", null },
                { 207, 75, 60, 105, 65, "Gligar", "Mountain", 35, 65, 85, "Ground", "Flying" },
                { 208, 85, 25, 200, 75, "Steelix", "Cave", 55, 65, 30, "Steel", "Ground" },
                { 209, 80, 190, 50, 60, "Snubbull", "Town", 40, 40, 30, "Fairy", null },
                { 210, 120, 75, 75, 90, "Granbull", "Town", 60, 60, 45, "Fairy", null },
                { 211, 95, 45, 85, 65, "Qwilfish", "Sea", 55, 55, 85, "Water", "Poison" },
                { 212, 130, 25, 100, 70, "Scizor", "Meadow", 55, 80, 65, "Bug", "Steel" },
                { 213, 10, 190, 230, 20, "Shuckle", "Mountain", 10, 230, 5, "Bug", "Rock" },
                { 214, 125, 45, 75, 80, "Heracross", "Forest", 40, 95, 85, "Bug", "Fighting" },
                { 215, 95, 60, 55, 55, "Sneasel", "Forest", 35, 75, 115, "Dark", "Ice" },
                { 216, 80, 120, 50, 60, "Teddiursa", "Mountain", 50, 50, 40, "Normal", null },
                { 217, 130, 60, 75, 90, "Ursaring", "Mountain", 75, 75, 55, "Normal", null },
                { 218, 40, 190, 40, 40, "Slugma", "Mountain", 70, 40, 20, "Fire", null },
                { 219, 50, 75, 120, 60, "Magcargo", "Mountain", 90, 80, 30, "Fire", "Rock" },
                { 220, 50, 225, 40, 50, "Swinub", "Cave", 30, 30, 50, "Ice", "Ground" },
                { 221, 100, 75, 80, 100, "Piloswine", "Cave", 60, 60, 50, "Ice", "Ground" },
                { 222, 55, 60, 95, 65, "Corsola", "Sea", 65, 95, 35, "Water", "Rock" },
                { 223, 65, 190, 35, 35, "Remoraid", "Sea", 65, 35, 65, "Water", null },
                { 224, 105, 75, 75, 75, "Octillery", "Sea", 105, 75, 45, "Water", null },
                { 225, 55, 45, 45, 45, "Delibird", "Mountain", 65, 45, 75, "Ice", "Flying" },
                { 226, 40, 25, 70, 85, "Mantine", "Sea", 80, 140, 70, "Water", "Flying" },
                { 227, 80, 25, 140, 65, "Skarmory", "Mountain", 40, 70, 70, "Steel", "Flying" },
                { 228, 60, 120, 30, 45, "Houndour", "Mountain", 80, 50, 65, "Dark", "Fire" },
                { 229, 90, 45, 50, 75, "Houndoom", "Mountain", 110, 80, 95, "Dark", "Fire" },
                { 230, 95, 45, 95, 75, "Kingdra", "Sea", 95, 95, 85, "Water", "Dragon" },
                { 231, 60, 120, 60, 90, "Phanpy", "Mountain", 40, 40, 40, "Ground", null },
                { 232, 120, 60, 120, 90, "Donphan", "Mountain", 60, 60, 50, "Ground", null },
                { 233, 80, 45, 90, 85, "Porygon2", "Town", 105, 95, 60, "Normal", null },
                { 234, 95, 45, 62, 73, "Stantler", "Forest", 85, 65, 85, "Normal", null },
                { 235, 20, 45, 35, 55, "Smeargle", "Town", 20, 45, 75, "Normal", null },
                { 236, 35, 75, 35, 35, "Tyrogue", "Town", 35, 35, 35, "Fighting", null },
                { 237, 95, 45, 95, 50, "Hitmontop", "Town", 35, 110, 70, "Fighting", null },
                { 238, 30, 45, 15, 45, "Smoochum", "Town", 85, 65, 65, "Ice", "Psychic" },
                { 239, 63, 45, 37, 45, "Elekid", "Meadow", 65, 55, 95, "Electric", null },
                { 240, 75, 45, 37, 45, "Magby", "Mountain", 70, 55, 83, "Fire", null },
                { 241, 80, 45, 105, 95, "Miltank", "Meadow", 40, 70, 100, "Normal", null },
                { 242, 10, 30, 10, 255, "Blissey", "Town", 75, 135, 55, "Normal", null },
                { 243, 85, 3, 75, 90, "Raikou", null, 115, 100, 115, "Electric", null },
                { 244, 115, 3, 85, 115, "Entei", null, 90, 75, 100, "Fire", null },
                { 245, 75, 3, 115, 100, "Suicune", null, 90, 115, 85, "Water", null },
                { 246, 64, 45, 50, 50, "Larvitar", "Mountain", 45, 50, 41, "Rock", "Ground" },
                { 247, 84, 45, 70, 70, "Pupitar", "Mountain", 65, 70, 51, "Rock", "Ground" },
                { 248, 134, 45, 110, 100, "Tyranitar", "Mountain", 95, 100, 61, "Rock", "Dark" },
                { 249, 90, 3, 130, 106, "Lugia", null, 90, 154, 110, "Psychic", "Flying" },
                { 250, 130, 3, 90, 106, "Ho-Oh", null, 110, 154, 90, "Fire", "Flying" },
                { 251, 100, 45, 100, 100, "Celebi", null, 100, 100, 100, "Psychic", "Grass" },
                { 252, 45, 45, 35, 40, "Treecko", "Forest", 65, 55, 70, "Grass", null },
                { 253, 65, 45, 45, 50, "Grovyle", "Forest", 85, 65, 95, "Grass", null },
                { 254, 85, 45, 65, 70, "Sceptile", "Forest", 105, 85, 120, "Grass", null },
                { 255, 60, 45, 40, 45, "Torchic", "Meadow", 70, 50, 45, "Fire", null },
                { 256, 85, 45, 60, 60, "Combusken", "Meadow", 85, 60, 55, "Fire", "Fighting" },
                { 257, 120, 45, 70, 80, "Blaziken", "Meadow", 110, 70, 80, "Fire", "Fighting" },
                { 258, 70, 45, 50, 50, "Mudkip", "Shore", 50, 50, 40, "Water", null },
                { 259, 85, 45, 70, 70, "Marshtomp", "Shore", 60, 70, 50, "Water", "Ground" },
                { 260, 110, 45, 90, 100, "Swampert", "Shore", 85, 90, 60, "Water", "Ground" },
                { 261, 55, 255, 35, 35, "Poochyena", "Meadow", 30, 30, 35, "Dark", null },
                { 262, 90, 127, 70, 70, "Mightyena", "Meadow", 60, 60, 70, "Dark", null },
                { 263, 30, 255, 41, 38, "Zigzagoon", "Meadow", 30, 41, 60, "Normal", null },
                { 264, 70, 90, 61, 78, "Linoone", "Meadow", 50, 61, 100, "Normal", null },
                { 265, 45, 255, 35, 45, "Wurmple", "Forest", 20, 30, 20, "Bug", null },
                { 266, 35, 120, 55, 50, "Silcoon", "Forest", 25, 25, 15, "Bug", null },
                { 267, 70, 45, 50, 60, "Beautifly", "Forest", 100, 50, 65, "Bug", "Flying" },
                { 268, 35, 120, 55, 50, "Cascoon", "Forest", 25, 25, 15, "Bug", null },
                { 269, 50, 45, 70, 60, "Dustox", "Forest", 50, 90, 65, "Bug", "Poison" },
                { 270, 30, 255, 30, 40, "Lotad", "Shore", 40, 50, 30, "Water", "Grass" },
                { 271, 50, 120, 50, 60, "Lombre", "Shore", 60, 70, 50, "Water", "Grass" },
                { 272, 70, 45, 70, 80, "Ludicolo", "Shore", 90, 100, 70, "Water", "Grass" },
                { 273, 40, 255, 50, 40, "Seedot", "Forest", 30, 30, 30, "Grass", null },
                { 274, 70, 120, 40, 70, "Nuzleaf", "Forest", 60, 40, 60, "Grass", "Dark" },
                { 275, 100, 45, 60, 90, "Shiftry", "Forest", 90, 60, 80, "Grass", "Dark" },
                { 276, 55, 200, 30, 40, "Taillow", "Meadow", 30, 30, 85, "Normal", "Flying" },
                { 277, 85, 45, 60, 60, "Swellow", "Meadow", 75, 50, 125, "Normal", "Flying" },
                { 278, 30, 190, 30, 40, "Wingull", "Sea", 55, 30, 85, "Water", "Flying" },
                { 279, 50, 45, 100, 60, "Pelipper", "Sea", 95, 70, 65, "Water", "Flying" },
                { 280, 25, 235, 25, 28, "Ralts", "Town", 45, 35, 40, "Psychic", "Fairy" },
                { 281, 35, 120, 35, 38, "Kirlia", "Town", 65, 55, 50, "Psychic", "Fairy" },
                { 282, 65, 45, 65, 68, "Gardevoir", "Town", 125, 115, 80, "Psychic", "Fairy" },
                { 283, 30, 200, 32, 40, "Surskit", "Shore", 50, 52, 65, "Bug", "Water" },
                { 284, 60, 75, 62, 70, "Masquerain", "Shore", 100, 82, 80, "Bug", "Flying" },
                { 285, 40, 255, 60, 60, "Shroomish", "Forest", 40, 60, 35, "Grass", null },
                { 286, 130, 90, 80, 60, "Breloom", "Forest", 60, 60, 70, "Grass", "Fighting" },
                { 287, 60, 255, 60, 60, "Slakoth", "Forest", 35, 35, 30, "Normal", null },
                { 288, 80, 120, 80, 80, "Vigoroth", "Forest", 55, 55, 90, "Normal", null },
                { 289, 160, 45, 100, 150, "Slaking", "Forest", 95, 65, 100, "Normal", null },
                { 290, 45, 255, 90, 31, "Nincada", "Forest", 30, 30, 40, "Bug", "Ground" },
                { 291, 90, 120, 45, 61, "Ninjask", "Forest", 50, 50, 160, "Bug", "Flying" },
                { 292, 90, 45, 45, 1, "Shedinja", "Forest", 30, 30, 40, "Bug", "Ghost" },
                { 293, 51, 190, 23, 64, "Whismur", "Cave", 51, 23, 28, "Normal", null },
                { 294, 71, 120, 43, 84, "Loudred", "Cave", 71, 43, 48, "Normal", null },
                { 295, 91, 45, 63, 104, "Exploud", "Cave", 91, 73, 68, "Normal", null },
                { 296, 60, 180, 30, 72, "Makuhita", "Mountain", 20, 30, 25, "Fighting", null },
                { 297, 120, 200, 60, 144, "Hariyama", "Mountain", 40, 60, 50, "Fighting", null },
                { 298, 20, 150, 40, 50, "Azurill", "Shore", 20, 40, 20, "Normal", "Fairy" },
                { 299, 45, 255, 135, 30, "Nosepass", "Cave", 45, 90, 30, "Rock", null },
                { 300, 45, 255, 45, 50, "Skitty", "Forest", 35, 35, 50, "Normal", null },
                { 301, 65, 60, 65, 70, "Delcatty", "Forest", 55, 55, 90, "Normal", null },
                { 302, 75, 45, 75, 50, "Sableye", "Cave", 65, 65, 50, "Dark", "Ghost" },
                { 303, 85, 45, 85, 50, "Mawile", "Cave", 55, 55, 50, "Steel", "Fairy" },
                { 304, 70, 180, 100, 50, "Aron", "Mountain", 40, 40, 30, "Steel", "Rock" },
                { 305, 90, 90, 140, 60, "Lairon", "Mountain", 50, 50, 40, "Steel", "Rock" },
                { 306, 110, 45, 180, 70, "Aggron", "Mountain", 60, 60, 50, "Steel", "Rock" },
                { 307, 40, 180, 55, 30, "Meditite", "Mountain", 40, 55, 60, "Fighting", "Psychic" },
                { 308, 60, 90, 75, 60, "Medicham", "Mountain", 60, 75, 80, "Fighting", "Psychic" },
                { 309, 45, 120, 40, 40, "Electrike", "Meadow", 65, 40, 65, "Electric", null },
                { 310, 75, 45, 60, 70, "Manectric", "Meadow", 105, 60, 105, "Electric", null },
                { 311, 50, 200, 40, 60, "Plusle", "Meadow", 85, 75, 95, "Electric", null },
                { 312, 40, 200, 50, 60, "Minun", "Meadow", 75, 85, 95, "Electric", null },
                { 313, 73, 150, 75, 65, "Volbeat", "Forest", 47, 85, 85, "Bug", null },
                { 314, 47, 150, 75, 65, "Illumise", "Forest", 73, 85, 85, "Bug", null },
                { 315, 60, 150, 45, 50, "Roselia", "Meadow", 100, 80, 65, "Grass", "Poison" },
                { 316, 43, 225, 53, 70, "Gulpin", "Meadow", 43, 53, 40, "Poison", null },
                { 317, 73, 75, 83, 100, "Swalot", "Meadow", 73, 83, 55, "Poison", null },
                { 318, 90, 225, 20, 45, "Carvanha", "Sea", 65, 20, 65, "Water", "Dark" },
                { 319, 120, 60, 40, 70, "Sharpedo", "Sea", 95, 40, 95, "Water", "Dark" },
                { 320, 70, 125, 35, 130, "Wailmer", "Sea", 70, 35, 60, "Water", null },
                { 321, 90, 60, 45, 170, "Wailord", "Sea", 90, 45, 60, "Water", null },
                { 322, 60, 255, 40, 60, "Numel", "Mountain", 65, 45, 35, "Fire", "Ground" },
                { 323, 100, 150, 70, 70, "Camerupt", "Mountain", 105, 75, 40, "Fire", "Ground" },
                { 324, 85, 90, 140, 70, "Torkoal", "Mountain", 85, 70, 20, "Fire", null },
                { 325, 25, 255, 35, 60, "Spoink", "Mountain", 70, 80, 60, "Psychic", null },
                { 326, 45, 60, 65, 80, "Grumpig", "Mountain", 90, 110, 80, "Psychic", null },
                { 327, 60, 255, 60, 60, "Spinda", "Mountain", 60, 60, 60, "Normal", null },
                { 328, 100, 255, 45, 45, "Trapinch", "Mountain", 45, 45, 10, "Ground", null },
                { 329, 70, 120, 50, 50, "Vibrava", "Mountain", 50, 50, 70, "Ground", "Dragon" },
                { 330, 100, 45, 80, 80, "Flygon", "Mountain", 80, 80, 100, "Ground", "Dragon" },
                { 331, 85, 190, 40, 50, "Cacnea", "Mountain", 85, 40, 35, "Grass", null },
                { 332, 115, 60, 60, 70, "Cacturne", "Mountain", 115, 60, 55, "Grass", "Dark" },
                { 333, 40, 255, 60, 45, "Swablu", "Forest", 40, 75, 50, "Normal", "Flying" },
                { 334, 70, 45, 90, 75, "Altaria", "Forest", 70, 105, 80, "Dragon", "Flying" },
                { 335, 115, 90, 60, 73, "Zangoose", "Meadow", 60, 60, 90, "Normal", null },
                { 336, 100, 90, 60, 73, "Seviper", "Meadow", 100, 60, 65, "Poison", null },
                { 337, 55, 45, 65, 90, "Lunatone", "Cave", 95, 85, 70, "Rock", "Psychic" },
                { 338, 95, 45, 85, 90, "Solrock", "Cave", 55, 65, 70, "Rock", "Psychic" },
                { 339, 48, 190, 43, 50, "Barboach", "Shore", 46, 41, 60, "Water", "Ground" },
                { 340, 78, 75, 73, 110, "Whiscash", "Shore", 76, 71, 60, "Water", "Ground" },
                { 341, 80, 205, 65, 43, "Corphish", "Shore", 50, 35, 35, "Water", null },
                { 342, 120, 155, 85, 63, "Crawdaunt", "Shore", 90, 55, 55, "Water", "Dark" },
                { 343, 40, 255, 55, 40, "Baltoy", "Mountain", 40, 70, 55, "Ground", "Psychic" },
                { 344, 70, 90, 105, 60, "Claydol", "Mountain", 70, 120, 75, "Ground", "Psychic" },
                { 345, 41, 45, 77, 66, "Lileep", "Sea", 61, 87, 23, "Rock", "Grass" },
                { 346, 81, 45, 97, 86, "Cradily", "Sea", 81, 107, 43, "Rock", "Grass" },
                { 347, 95, 45, 50, 45, "Anorith", "Shore", 40, 50, 75, "Rock", "Bug" },
                { 348, 125, 45, 100, 75, "Armaldo", "Shore", 70, 80, 45, "Rock", "Bug" },
                { 349, 15, 255, 20, 20, "Feebas", "Shore", 10, 55, 80, "Water", null },
                { 350, 60, 60, 79, 95, "Milotic", "Shore", 100, 125, 81, "Water", null },
                { 351, 70, 45, 70, 70, "Castform", "Meadow", 70, 70, 70, "Normal", null },
                { 352, 90, 200, 70, 60, "Kecleon", "Forest", 60, 120, 40, "Normal", null },
                { 353, 75, 225, 35, 44, "Shuppet", "Town", 63, 33, 45, "Ghost", null },
                { 354, 115, 45, 65, 64, "Banette", "Town", 83, 63, 65, "Ghost", null },
                { 355, 40, 190, 90, 20, "Duskull", "Forest", 30, 90, 25, "Ghost", null },
                { 356, 70, 90, 130, 40, "Dusclops", "Forest", 60, 130, 25, "Ghost", null },
                { 357, 68, 200, 83, 99, "Tropius", "Forest", 72, 87, 51, "Grass", "Flying" },
                { 358, 50, 45, 80, 75, "Chimecho", "Meadow", 95, 90, 65, "Psychic", null },
                { 359, 130, 30, 60, 65, "Absol", "Mountain", 75, 60, 75, "Dark", null },
                { 360, 23, 125, 48, 95, "Wynaut", "Cave", 23, 48, 23, "Psychic", null },
                { 361, 50, 190, 50, 50, "Snorunt", "Cave", 50, 50, 50, "Ice", null },
                { 362, 80, 75, 80, 80, "Glalie", "Cave", 80, 80, 80, "Ice", null },
                { 363, 40, 255, 50, 70, "Spheal", "Sea", 55, 50, 25, "Ice", "Water" },
                { 364, 60, 120, 70, 90, "Sealeo", "Sea", 75, 70, 45, "Ice", "Water" },
                { 365, 80, 45, 90, 110, "Walrein", "Sea", 95, 90, 65, "Ice", "Water" },
                { 366, 64, 255, 85, 35, "Clamperl", "Sea", 74, 55, 32, "Water", null },
                { 367, 104, 60, 105, 55, "Huntail", "Sea", 94, 75, 52, "Water", null },
                { 368, 84, 60, 105, 55, "Gorebyss", "Sea", 114, 75, 52, "Water", null },
                { 369, 90, 25, 130, 100, "Relicanth", "Sea", 45, 65, 55, "Water", "Rock" },
                { 370, 30, 225, 55, 43, "Luvdisc", "Sea", 40, 65, 97, "Water", null },
                { 371, 75, 45, 60, 45, "Bagon", "Mountain", 40, 30, 50, "Dragon", null },
                { 372, 95, 45, 100, 65, "Shelgon", "Mountain", 60, 50, 50, "Dragon", null },
                { 373, 135, 45, 80, 95, "Salamence", "Mountain", 110, 80, 100, "Dragon", "Flying" },
                { 374, 55, 3, 80, 40, "Beldum", "Mountain", 35, 60, 30, "Steel", "Psychic" },
                { 375, 75, 3, 100, 60, "Metang", "Mountain", 55, 80, 50, "Steel", "Psychic" },
                { 376, 135, 3, 130, 80, "Metagross", "Mountain", 95, 90, 70, "Steel", "Psychic" },
                { 377, 100, 3, 200, 80, "Regirock", null, 50, 100, 50, "Rock", null },
                { 378, 50, 3, 100, 80, "Regice", null, 100, 200, 50, "Ice", null },
                { 379, 75, 3, 150, 80, "Registeel", null, 75, 150, 50, "Steel", null },
                { 380, 80, 3, 90, 80, "Latias", null, 110, 130, 110, "Dragon", "Psychic" },
                { 381, 90, 3, 80, 80, "Latios", null, 130, 110, 110, "Dragon", "Psychic" },
                { 382, 100, 3, 90, 100, "Kyogre", null, 150, 140, 90, "Water", null },
                { 383, 150, 3, 140, 100, "Groudon", null, 100, 90, 90, "Ground", null },
                { 384, 150, 45, 90, 105, "Rayquaza", null, 150, 90, 95, "Dragon", "Flying" },
                { 385, 100, 3, 100, 100, "Jirachi", null, 100, 100, 100, "Steel", "Psychic" },
                { 386, 150, 3, 50, 50, "Deoxys", null, 150, 50, 150, "Psychic", null }
            });

        // The trainers from before the passports get a random number too. The row number makes it unique.
        migrationBuilder.Sql("""
            UPDATE players SET trainer_id = numbered.id
            FROM (SELECT id AS player, 10000000 + (row_number() OVER (ORDER BY random()) * 7368787 % 90000000)::int AS id FROM players) AS numbered
            WHERE players.id = numbered.player;
            """);

        migrationBuilder.CreateIndex(
            name: "ix_players_trainer_id",
            table: "players",
            column: "trainer_id",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "ix_players_trainer_id",
            table: "players");

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 152);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 153);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 154);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 155);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 156);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 157);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 158);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 159);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 160);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 161);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 162);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 163);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 164);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 165);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 166);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 167);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 168);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 169);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 170);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 171);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 172);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 173);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 174);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 175);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 176);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 177);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 178);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 179);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 180);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 181);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 182);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 183);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 184);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 185);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 186);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 187);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 188);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 189);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 190);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 191);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 192);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 193);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 194);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 195);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 196);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 197);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 198);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 199);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 200);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 201);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 202);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 203);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 204);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 205);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 206);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 207);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 208);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 209);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 210);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 211);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 212);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 213);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 214);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 215);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 216);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 217);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 218);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 219);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 220);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 221);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 222);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 223);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 224);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 225);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 226);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 227);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 228);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 229);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 230);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 231);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 232);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 233);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 234);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 235);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 236);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 237);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 238);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 239);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 240);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 241);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 242);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 243);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 244);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 245);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 246);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 247);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 248);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 249);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 250);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 251);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 252);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 253);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 254);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 255);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 256);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 257);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 258);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 259);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 260);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 261);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 262);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 263);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 264);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 265);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 266);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 267);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 268);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 269);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 270);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 271);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 272);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 273);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 274);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 275);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 276);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 277);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 278);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 279);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 280);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 281);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 282);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 283);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 284);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 285);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 286);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 287);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 288);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 289);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 290);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 291);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 292);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 293);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 294);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 295);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 296);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 297);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 298);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 299);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 300);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 301);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 302);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 303);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 304);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 305);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 306);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 307);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 308);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 309);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 310);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 311);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 312);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 313);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 314);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 315);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 316);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 317);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 318);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 319);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 320);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 321);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 322);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 323);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 324);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 325);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 326);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 327);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 328);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 329);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 330);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 331);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 332);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 333);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 334);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 335);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 336);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 337);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 338);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 339);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 340);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 341);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 342);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 343);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 344);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 345);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 346);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 347);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 348);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 349);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 350);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 351);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 352);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 353);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 354);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 355);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 356);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 357);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 358);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 359);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 360);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 361);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 362);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 363);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 364);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 365);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 366);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 367);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 368);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 369);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 370);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 371);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 372);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 373);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 374);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 375);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 376);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 377);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 378);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 379);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 380);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 381);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 382);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 383);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 384);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 385);

        migrationBuilder.DeleteData(
            table: "species",
            keyColumn: "id",
            keyValue: 386);

        migrationBuilder.DropColumn(
            name: "place",
            table: "species");

        migrationBuilder.DropColumn(
            name: "hometown",
            table: "players");

        migrationBuilder.DropColumn(
            name: "open_regions",
            table: "players");

        migrationBuilder.DropColumn(
            name: "region",
            table: "players");

        migrationBuilder.DropColumn(
            name: "trainer_id",
            table: "players");
    }
}
