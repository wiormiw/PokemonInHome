using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PokemonInHome.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261222055202_Initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "data_protection_keys",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                friendly_name = table.Column<string>(type: "text", nullable: true),
                xml = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_data_protection_keys", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "outbox_messages",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                type = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                payload = table.Column<string>(type: "jsonb", nullable: false),
                occurred_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                trace_parent = table.Column<string>(type: "character varying(55)", maxLength: 55, nullable: true),
                processed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                attempts = table.Column<int>(type: "integer", nullable: false),
                last_error = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_outbox_messages", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "players",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                normalized_name = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_players", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "species",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false),
                name = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                type1 = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                type2 = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                hp = table.Column<int>(type: "integer", nullable: false),
                attack = table.Column<int>(type: "integer", nullable: false),
                defense = table.Column<int>(type: "integer", nullable: false),
                special_attack = table.Column<int>(type: "integer", nullable: false),
                special_defense = table.Column<int>(type: "integer", nullable: false),
                speed = table.Column<int>(type: "integer", nullable: false),
                capture_rate = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_species", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "users",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                user_name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                normalized_user_name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                normalized_email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                email_confirmed = table.Column<bool>(type: "boolean", nullable: false),
                password_hash = table.Column<string>(type: "text", nullable: true),
                security_stamp = table.Column<string>(type: "text", nullable: true),
                concurrency_stamp = table.Column<string>(type: "text", nullable: true),
                phone_number = table.Column<string>(type: "text", nullable: true),
                phone_number_confirmed = table.Column<bool>(type: "boolean", nullable: false),
                two_factor_enabled = table.Column<bool>(type: "boolean", nullable: false),
                lockout_end = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                lockout_enabled = table.Column<bool>(type: "boolean", nullable: false),
                access_failed_count = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_users", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "encounters",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                player_id = table.Column<Guid>(type: "uuid", nullable: false),
                species_id = table.Column<int>(type: "integer", nullable: false),
                level = table.Column<int>(type: "integer", nullable: false),
                state = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                started_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ivs_attack = table.Column<int>(type: "integer", nullable: false),
                ivs_defense = table.Column<int>(type: "integer", nullable: false),
                ivs_hp = table.Column<int>(type: "integer", nullable: false),
                ivs_special_attack = table.Column<int>(type: "integer", nullable: false),
                ivs_special_defense = table.Column<int>(type: "integer", nullable: false),
                ivs_speed = table.Column<int>(type: "integer", nullable: false),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_encounters", x => x.id);
                table.ForeignKey(
                    name: "fk_encounters_players_player_id",
                    column: x => x.player_id,
                    principalTable: "players",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_encounters_species_species_id",
                    column: x => x.species_id,
                    principalTable: "species",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "pokedex_entries",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                player_id = table.Column<Guid>(type: "uuid", nullable: false),
                species_id = table.Column<int>(type: "integer", nullable: false),
                seen_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                caught_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_pokedex_entries", x => x.id);
                table.ForeignKey(
                    name: "fk_pokedex_entries_players_player_id",
                    column: x => x.player_id,
                    principalTable: "players",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_pokedex_entries_species_species_id",
                    column: x => x.species_id,
                    principalTable: "species",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "user_claims",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                user_id = table.Column<Guid>(type: "uuid", nullable: false),
                claim_type = table.Column<string>(type: "text", nullable: true),
                claim_value = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_user_claims", x => x.id);
                table.ForeignKey(
                    name: "fk_user_claims_users_user_id",
                    column: x => x.user_id,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "user_logins",
            columns: table => new
            {
                login_provider = table.Column<string>(type: "text", nullable: false),
                provider_key = table.Column<string>(type: "text", nullable: false),
                provider_display_name = table.Column<string>(type: "text", nullable: true),
                user_id = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_user_logins", x => new { x.login_provider, x.provider_key });
                table.ForeignKey(
                    name: "fk_user_logins_users_user_id",
                    column: x => x.user_id,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "user_tokens",
            columns: table => new
            {
                user_id = table.Column<Guid>(type: "uuid", nullable: false),
                login_provider = table.Column<string>(type: "text", nullable: false),
                name = table.Column<string>(type: "text", nullable: false),
                value = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_user_tokens", x => new { x.user_id, x.login_provider, x.name });
                table.ForeignKey(
                    name: "fk_user_tokens_users_user_id",
                    column: x => x.user_id,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            table: "species",
            columns: new[] { "id", "attack", "capture_rate", "defense", "hp", "name", "special_attack", "special_defense", "speed", "type1", "type2" },
            values: new object[,]
            {
                { 1, 49, 45, 49, 45, "Bulbasaur", 65, 65, 45, "Grass", "Poison" },
                { 2, 62, 45, 63, 60, "Ivysaur", 80, 80, 60, "Grass", "Poison" },
                { 3, 82, 45, 83, 80, "Venusaur", 100, 100, 80, "Grass", "Poison" },
                { 4, 52, 45, 43, 39, "Charmander", 60, 50, 65, "Fire", null },
                { 5, 64, 45, 58, 58, "Charmeleon", 80, 65, 80, "Fire", null },
                { 6, 84, 45, 78, 78, "Charizard", 109, 85, 100, "Fire", "Flying" },
                { 7, 48, 45, 65, 44, "Squirtle", 50, 64, 43, "Water", null },
                { 8, 63, 45, 80, 59, "Wartortle", 65, 80, 58, "Water", null },
                { 9, 83, 45, 100, 79, "Blastoise", 85, 105, 78, "Water", null },
                { 10, 30, 255, 35, 45, "Caterpie", 20, 20, 45, "Bug", null },
                { 11, 20, 120, 55, 50, "Metapod", 25, 25, 30, "Bug", null },
                { 12, 45, 45, 50, 60, "Butterfree", 90, 80, 70, "Bug", "Flying" },
                { 13, 35, 255, 30, 40, "Weedle", 20, 20, 50, "Bug", "Poison" },
                { 14, 25, 120, 50, 45, "Kakuna", 25, 25, 35, "Bug", "Poison" },
                { 15, 90, 45, 40, 65, "Beedrill", 45, 80, 75, "Bug", "Poison" },
                { 16, 45, 255, 40, 40, "Pidgey", 35, 35, 56, "Normal", "Flying" },
                { 17, 60, 120, 55, 63, "Pidgeotto", 50, 50, 71, "Normal", "Flying" },
                { 18, 80, 45, 75, 83, "Pidgeot", 70, 70, 101, "Normal", "Flying" },
                { 19, 56, 255, 35, 30, "Rattata", 25, 35, 72, "Normal", null },
                { 20, 81, 127, 60, 55, "Raticate", 50, 70, 97, "Normal", null },
                { 21, 60, 255, 30, 40, "Spearow", 31, 31, 70, "Normal", "Flying" },
                { 22, 90, 90, 65, 65, "Fearow", 61, 61, 100, "Normal", "Flying" },
                { 23, 60, 255, 44, 35, "Ekans", 40, 54, 55, "Poison", null },
                { 24, 95, 90, 69, 60, "Arbok", 65, 79, 80, "Poison", null },
                { 25, 55, 190, 40, 35, "Pikachu", 50, 50, 90, "Electric", null },
                { 26, 90, 75, 55, 60, "Raichu", 90, 80, 110, "Electric", null },
                { 27, 75, 255, 85, 50, "Sandshrew", 20, 30, 40, "Ground", null },
                { 28, 100, 90, 110, 75, "Sandslash", 45, 55, 65, "Ground", null },
                { 29, 47, 235, 52, 55, "Nidoran♀", 40, 40, 41, "Poison", null },
                { 30, 62, 120, 67, 70, "Nidorina", 55, 55, 56, "Poison", null },
                { 31, 92, 45, 87, 90, "Nidoqueen", 75, 85, 76, "Poison", "Ground" },
                { 32, 57, 235, 40, 46, "Nidoran♂", 40, 40, 50, "Poison", null },
                { 33, 72, 120, 57, 61, "Nidorino", 55, 55, 65, "Poison", null },
                { 34, 102, 45, 77, 81, "Nidoking", 85, 75, 85, "Poison", "Ground" },
                { 35, 45, 150, 48, 70, "Clefairy", 60, 65, 35, "Fairy", null },
                { 36, 70, 25, 73, 95, "Clefable", 95, 90, 60, "Fairy", null },
                { 37, 41, 190, 40, 38, "Vulpix", 50, 65, 65, "Fire", null },
                { 38, 76, 75, 75, 73, "Ninetales", 81, 100, 100, "Fire", null },
                { 39, 45, 170, 20, 115, "Jigglypuff", 45, 25, 20, "Normal", "Fairy" },
                { 40, 70, 50, 45, 140, "Wigglytuff", 85, 50, 45, "Normal", "Fairy" },
                { 41, 45, 255, 35, 40, "Zubat", 30, 40, 55, "Poison", "Flying" },
                { 42, 80, 90, 70, 75, "Golbat", 65, 75, 90, "Poison", "Flying" },
                { 43, 50, 255, 55, 45, "Oddish", 75, 65, 30, "Grass", "Poison" },
                { 44, 65, 120, 70, 60, "Gloom", 85, 75, 40, "Grass", "Poison" },
                { 45, 80, 45, 85, 75, "Vileplume", 110, 90, 50, "Grass", "Poison" },
                { 46, 70, 190, 55, 35, "Paras", 45, 55, 25, "Bug", "Grass" },
                { 47, 95, 75, 80, 60, "Parasect", 60, 80, 30, "Bug", "Grass" },
                { 48, 55, 190, 50, 60, "Venonat", 40, 55, 45, "Bug", "Poison" },
                { 49, 65, 75, 60, 70, "Venomoth", 90, 75, 90, "Bug", "Poison" },
                { 50, 55, 255, 25, 10, "Diglett", 35, 45, 95, "Ground", null },
                { 51, 100, 50, 50, 35, "Dugtrio", 50, 70, 120, "Ground", null },
                { 52, 45, 255, 35, 40, "Meowth", 40, 40, 90, "Normal", null },
                { 53, 70, 90, 60, 65, "Persian", 65, 65, 115, "Normal", null },
                { 54, 52, 190, 48, 50, "Psyduck", 65, 50, 55, "Water", null },
                { 55, 82, 75, 78, 80, "Golduck", 95, 80, 85, "Water", null },
                { 56, 80, 190, 35, 40, "Mankey", 35, 45, 70, "Fighting", null },
                { 57, 105, 75, 60, 65, "Primeape", 60, 70, 95, "Fighting", null },
                { 58, 70, 190, 45, 55, "Growlithe", 70, 50, 60, "Fire", null },
                { 59, 110, 75, 80, 90, "Arcanine", 100, 80, 95, "Fire", null },
                { 60, 50, 255, 40, 40, "Poliwag", 40, 40, 90, "Water", null },
                { 61, 65, 120, 65, 65, "Poliwhirl", 50, 50, 90, "Water", null },
                { 62, 95, 45, 95, 90, "Poliwrath", 70, 90, 70, "Water", "Fighting" },
                { 63, 20, 200, 15, 25, "Abra", 105, 55, 90, "Psychic", null },
                { 64, 35, 100, 30, 40, "Kadabra", 120, 70, 105, "Psychic", null },
                { 65, 50, 50, 45, 55, "Alakazam", 135, 95, 120, "Psychic", null },
                { 66, 80, 180, 50, 70, "Machop", 35, 35, 35, "Fighting", null },
                { 67, 100, 90, 70, 80, "Machoke", 50, 60, 45, "Fighting", null },
                { 68, 130, 45, 80, 90, "Machamp", 65, 85, 55, "Fighting", null },
                { 69, 75, 255, 35, 50, "Bellsprout", 70, 30, 40, "Grass", "Poison" },
                { 70, 90, 120, 50, 65, "Weepinbell", 85, 45, 55, "Grass", "Poison" },
                { 71, 105, 45, 65, 80, "Victreebel", 100, 70, 70, "Grass", "Poison" },
                { 72, 40, 190, 35, 40, "Tentacool", 50, 100, 70, "Water", "Poison" },
                { 73, 70, 60, 65, 80, "Tentacruel", 80, 120, 100, "Water", "Poison" },
                { 74, 80, 255, 100, 40, "Geodude", 30, 30, 20, "Rock", "Ground" },
                { 75, 95, 120, 115, 55, "Graveler", 45, 45, 35, "Rock", "Ground" },
                { 76, 120, 45, 130, 80, "Golem", 55, 65, 45, "Rock", "Ground" },
                { 77, 85, 190, 55, 50, "Ponyta", 65, 65, 90, "Fire", null },
                { 78, 100, 60, 70, 65, "Rapidash", 80, 80, 105, "Fire", null },
                { 79, 65, 190, 65, 90, "Slowpoke", 40, 40, 15, "Water", "Psychic" },
                { 80, 75, 75, 110, 95, "Slowbro", 100, 80, 30, "Water", "Psychic" },
                { 81, 35, 190, 70, 25, "Magnemite", 95, 55, 45, "Electric", "Steel" },
                { 82, 60, 60, 95, 50, "Magneton", 120, 70, 70, "Electric", "Steel" },
                { 83, 90, 45, 55, 52, "Farfetch’d", 58, 62, 60, "Normal", "Flying" },
                { 84, 85, 190, 45, 35, "Doduo", 35, 35, 75, "Normal", "Flying" },
                { 85, 110, 45, 70, 60, "Dodrio", 60, 60, 110, "Normal", "Flying" },
                { 86, 45, 190, 55, 65, "Seel", 45, 70, 45, "Water", null },
                { 87, 70, 75, 80, 90, "Dewgong", 70, 95, 70, "Water", "Ice" },
                { 88, 80, 190, 50, 80, "Grimer", 40, 50, 25, "Poison", null },
                { 89, 105, 75, 75, 105, "Muk", 65, 100, 50, "Poison", null },
                { 90, 65, 190, 100, 30, "Shellder", 45, 25, 40, "Water", null },
                { 91, 95, 60, 180, 50, "Cloyster", 85, 45, 70, "Water", "Ice" },
                { 92, 35, 190, 30, 30, "Gastly", 100, 35, 80, "Ghost", "Poison" },
                { 93, 50, 90, 45, 45, "Haunter", 115, 55, 95, "Ghost", "Poison" },
                { 94, 65, 45, 60, 60, "Gengar", 130, 75, 110, "Ghost", "Poison" },
                { 95, 45, 45, 160, 35, "Onix", 30, 45, 70, "Rock", "Ground" },
                { 96, 48, 190, 45, 60, "Drowzee", 43, 90, 42, "Psychic", null },
                { 97, 73, 75, 70, 85, "Hypno", 73, 115, 67, "Psychic", null },
                { 98, 105, 225, 90, 30, "Krabby", 25, 25, 50, "Water", null },
                { 99, 130, 60, 115, 55, "Kingler", 50, 50, 75, "Water", null },
                { 100, 30, 190, 50, 40, "Voltorb", 55, 55, 100, "Electric", null },
                { 101, 50, 60, 70, 60, "Electrode", 80, 80, 150, "Electric", null },
                { 102, 40, 90, 80, 60, "Exeggcute", 60, 45, 40, "Grass", "Psychic" },
                { 103, 95, 45, 85, 95, "Exeggutor", 125, 75, 55, "Grass", "Psychic" },
                { 104, 50, 190, 95, 50, "Cubone", 40, 50, 35, "Ground", null },
                { 105, 80, 75, 110, 60, "Marowak", 50, 80, 45, "Ground", null },
                { 106, 120, 45, 53, 50, "Hitmonlee", 35, 110, 87, "Fighting", null },
                { 107, 105, 45, 79, 50, "Hitmonchan", 35, 110, 76, "Fighting", null },
                { 108, 55, 45, 75, 90, "Lickitung", 60, 75, 30, "Normal", null },
                { 109, 65, 190, 95, 40, "Koffing", 60, 45, 35, "Poison", null },
                { 110, 90, 60, 120, 65, "Weezing", 85, 70, 60, "Poison", null },
                { 111, 85, 120, 95, 80, "Rhyhorn", 30, 30, 25, "Ground", "Rock" },
                { 112, 130, 60, 120, 105, "Rhydon", 45, 45, 40, "Ground", "Rock" },
                { 113, 5, 30, 5, 250, "Chansey", 35, 105, 50, "Normal", null },
                { 114, 55, 45, 115, 65, "Tangela", 100, 40, 60, "Grass", null },
                { 115, 95, 45, 80, 105, "Kangaskhan", 40, 80, 90, "Normal", null },
                { 116, 40, 225, 70, 30, "Horsea", 70, 25, 60, "Water", null },
                { 117, 65, 75, 95, 55, "Seadra", 95, 45, 85, "Water", null },
                { 118, 67, 225, 60, 45, "Goldeen", 35, 50, 63, "Water", null },
                { 119, 92, 60, 65, 80, "Seaking", 65, 80, 68, "Water", null },
                { 120, 45, 225, 55, 30, "Staryu", 70, 55, 85, "Water", null },
                { 121, 75, 60, 85, 60, "Starmie", 100, 85, 115, "Water", "Psychic" },
                { 122, 45, 45, 65, 40, "Mr. Mime", 100, 120, 90, "Psychic", "Fairy" },
                { 123, 110, 45, 80, 70, "Scyther", 55, 80, 105, "Bug", "Flying" },
                { 124, 50, 45, 35, 65, "Jynx", 115, 95, 95, "Ice", "Psychic" },
                { 125, 83, 45, 57, 65, "Electabuzz", 95, 85, 105, "Electric", null },
                { 126, 95, 45, 57, 65, "Magmar", 100, 85, 93, "Fire", null },
                { 127, 125, 45, 100, 65, "Pinsir", 55, 70, 85, "Bug", null },
                { 128, 100, 45, 95, 75, "Tauros", 40, 70, 110, "Normal", null },
                { 129, 10, 255, 55, 20, "Magikarp", 15, 20, 80, "Water", null },
                { 130, 125, 45, 79, 95, "Gyarados", 60, 100, 81, "Water", "Flying" },
                { 131, 85, 45, 80, 130, "Lapras", 85, 95, 60, "Water", "Ice" },
                { 132, 48, 35, 48, 48, "Ditto", 48, 48, 48, "Normal", null },
                { 133, 55, 45, 50, 55, "Eevee", 45, 65, 55, "Normal", null },
                { 134, 65, 45, 60, 130, "Vaporeon", 110, 95, 65, "Water", null },
                { 135, 65, 45, 60, 65, "Jolteon", 110, 95, 130, "Electric", null },
                { 136, 130, 45, 60, 65, "Flareon", 95, 110, 65, "Fire", null },
                { 137, 60, 45, 70, 65, "Porygon", 85, 75, 40, "Normal", null },
                { 138, 40, 45, 100, 35, "Omanyte", 90, 55, 35, "Rock", "Water" },
                { 139, 60, 45, 125, 70, "Omastar", 115, 70, 55, "Rock", "Water" },
                { 140, 80, 45, 90, 30, "Kabuto", 55, 45, 55, "Rock", "Water" },
                { 141, 115, 45, 105, 60, "Kabutops", 65, 70, 80, "Rock", "Water" },
                { 142, 105, 45, 65, 80, "Aerodactyl", 60, 75, 130, "Rock", "Flying" },
                { 143, 110, 25, 65, 160, "Snorlax", 65, 110, 30, "Normal", null },
                { 144, 85, 3, 100, 90, "Articuno", 95, 125, 85, "Ice", "Flying" },
                { 145, 90, 3, 85, 90, "Zapdos", 125, 90, 100, "Electric", "Flying" },
                { 146, 100, 3, 90, 90, "Moltres", 125, 85, 90, "Fire", "Flying" },
                { 147, 64, 45, 45, 41, "Dratini", 50, 50, 50, "Dragon", null },
                { 148, 84, 45, 65, 61, "Dragonair", 70, 70, 70, "Dragon", null },
                { 149, 134, 45, 95, 91, "Dragonite", 100, 100, 80, "Dragon", "Flying" },
                { 150, 110, 3, 90, 106, "Mewtwo", 154, 90, 130, "Psychic", null },
                { 151, 100, 45, 100, 100, "Mew", 100, 100, 100, "Psychic", null }
            });

        migrationBuilder.CreateIndex(
            name: "ix_encounters_one_active",
            table: "encounters",
            column: "player_id",
            unique: true,
            filter: "state = 'Active'");

        migrationBuilder.CreateIndex(
            name: "ix_encounters_player_id_started_at",
            table: "encounters",
            columns: new[] { "player_id", "started_at" });

        migrationBuilder.CreateIndex(
            name: "ix_encounters_species_id",
            table: "encounters",
            column: "species_id");

        migrationBuilder.CreateIndex(
            name: "ix_outbox_messages_occurred_at",
            table: "outbox_messages",
            column: "occurred_at",
            filter: "processed_at IS NULL");

        migrationBuilder.CreateIndex(
            name: "ix_players_normalized_name",
            table: "players",
            column: "normalized_name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_pokedex_entries_player_id_species_id",
            table: "pokedex_entries",
            columns: new[] { "player_id", "species_id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_pokedex_entries_species_id",
            table: "pokedex_entries",
            column: "species_id");

        migrationBuilder.CreateIndex(
            name: "ix_user_claims_user_id",
            table: "user_claims",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "ix_user_logins_user_id",
            table: "user_logins",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "EmailIndex",
            table: "users",
            column: "normalized_email");

        migrationBuilder.CreateIndex(
            name: "UserNameIndex",
            table: "users",
            column: "normalized_user_name",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "data_protection_keys");

        migrationBuilder.DropTable(
            name: "encounters");

        migrationBuilder.DropTable(
            name: "outbox_messages");

        migrationBuilder.DropTable(
            name: "pokedex_entries");

        migrationBuilder.DropTable(
            name: "user_claims");

        migrationBuilder.DropTable(
            name: "user_logins");

        migrationBuilder.DropTable(
            name: "user_tokens");

        migrationBuilder.DropTable(
            name: "players");

        migrationBuilder.DropTable(
            name: "species");

        migrationBuilder.DropTable(
            name: "users");
    }
}
