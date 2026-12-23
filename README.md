# Pokémon In Home

Walk through Kanto, Johto and Hoenn, catch Pokémon, fill your Pokédex, and trade and fight with trainers that you know, live.

![A trainer at a crossing in the meadow](docs/images/world.png)

| | |
|---|---|
| ![A rare Croconaw in the meadow, with 3 of its kind in the box](docs/images/encounter.png) | ![Croconaw against Hoppip in the battle room](docs/images/battle.png) |
| **Meet** Pokémon where they live, and throw | **Fight** with a friend, live |
| ![A trainer in a rowing boat on the deep water](docs/images/boat.png) | ![A trainer with a lamp in a dark cave](docs/images/cave.png) |
| **Swim and row.** The strong ones live in the deep water | **Bring a lamp.** In the cave you see only eyes |
| ![A ship on the way to Hoenn](docs/images/trip.png) | ![The start menu, with Pokémon that visit it](docs/images/start.png) |
| **Travel** to another region, by ship or by plane | **Pause** with Esc. Different Pokémon visit the menu |
| ![The Pokédex of Hoenn, with 74 of 135 caught](docs/images/pokedex.png) | ![The box, with 103 Pokémon](docs/images/box.png) |
| **Fill** the Pokédex, one region at a time | **Keep** everything you caught in the box |
| ![Eight trading cards, from Common to Secret rare](docs/images/cards.png) | ![The trainer card, with catches, battles and team](docs/images/trainer-card.png) |
| **Collect** trading cards. Rarity, colors and level decide how a card looks, and its code proves that it is real | **Save** your trainer card |

Keys: arrows or WASD to walk, Shift or R to run, C to follow the compass, M for the music, Esc to pause and to set the volume of the music and the sounds. P, B, K, F, L, T and N open the passport, box, Pokédex, friends, battle log, trades and news.

The backend is ASP.NET Core on .NET 11 / C# 15 with PostgreSQL, Redis and S3 storage: Clean Architecture, aggregates, and two kinds of domain event. The web client in `client/` is SvelteKit: dress your trainer, walk, meet, throw, catch, share the card, travel with the passport, and look after the box and the Pokédex, and trade, fight, chat and share gifts with friends, and read their news. The people who run the game have their own client in `admin/`. The Android app in `mobile/` is .NET MAUI: look for a Pokémon, throw, and trade, fight and chat with the same friends and the same box, without the world to walk in.

The music is original: songs for the meadow, town, forest, sea and cave, and for meetings, stronger the rarer the Pokémon is. They are written as notes in `client/src/lib/game/song.ts`, and the browser plays them. The sound effects are made the same way, in `effects.ts`. This is a fan project to learn from. Pokémon names and images belong to Nintendo, Game Freak and The Pokémon Company. The species data comes from [PokeAPI](https://pokeapi.co).

## Run it

You need the .NET 11 SDK, Docker, Node 26 and pnpm 12.

```bash
# Postgres, Redis, S3 storage, the API on http://localhost:5080, the game on http://localhost:5173, the admin client on http://admin.localhost:5174, and the Aspire dashboard.
dotnet user-secrets set Parameters:postgres-password <password> --project src/PokemonInHome.AppHost
dotnet run --project src/PokemonInHome.AppHost

# All tests. The integration tests start their own Postgres, Redis, S3 storage and mail server.
dotnet test --solution PokemonInHome.slnx

# The client: types and tests.
cd client && pnpm install && pnpm check && pnpm test
cd admin && pnpm install && pnpm check

# A second trainer to fight with when you play alone. It stays online until you stop it.
cd client && pnpm rival YourTrainerName
```

For the API alone, use `src/PokemonInHome.Api/PokemonInHome.Api.http`, or open the API reference at `http://localhost:5080/scalar`.

In production the API serves the built client too, so the game has one origin and needs no CORS. See [Put it on a server](#put-it-on-a-server).

## The Android app

![The menu, a battle, a trading card and a chat on a phone](docs/images/phone.png)

It needs the .NET 11 SDK with the `maui-android` workload, the Android SDK, and JDK 25 (27 is too new for it). It is not in `PokemonInHome.slnx`, so the server builds without them.

```bash
# Its rules and its API client, without an emulator.
dotnet test mobile/PokemonInHome.Mobile.Tests

# An APK that you can install, in bin/Release/net11.0-android.
dotnet build mobile/PokemonInHome.Mobile -c Release

# A phone on a cable reaches the API of the AppHost as http://localhost:5080 after this.
adb reverse tcp:5080 tcp:5080
```

The first screen asks for the address of the server. Without your own key the APK has the debug key of the machine that built it: good to try, but make a key and keep it before you give the app to others, because Android only takes an update with the same key.

To play over Wi-Fi, the phone needs an address that the network can reach. The AppHost only listens on this computer, so pass it on: `socat TCP-LISTEN:5080,bind=<your IP>,fork,reuseaddr TCP:127.0.0.1:5080`, open port 5080 of your firewall for the network at home, and try `http://<your IP>:5080/health/live` in the browser of the phone.

The music, the sounds, the two kinds of cards and the trip to another region are the ones of the browser game: `client/src/phone.ts` is built into one script that runs in a web view behind the app. After a change to one of them, run `pnpm phone` in `client/`. A test fails when you forget it.

When a legend is near, the sky over Catch changes and a button follows the light. A trip to another region goes by ship or by plane, the same as in the browser. The app does not have the news, changing clothes and notifications while it is closed.

## Emails

The game sends three: confirm your email, choose a new password, and your password changed. Players can play before they confirm.

On your machine, all emails stay in a test mailbox. Open **Emails** on the `mail` resource in the Aspire dashboard to read them.

To send real ones through Gmail, turn on 2-Step Verification, make an [app password](https://myaccount.google.com/apppasswords), and restart the AppHost after:

```bash
dotnet user-secrets set Mail:UserName <you>@gmail.com --project src/PokemonInHome.AppHost
dotnet user-secrets set Parameters:mail-password <app password without spaces> --project src/PokemonInHome.AppHost
```

Remove `Mail:UserName` to go back to the test mailbox. Another provider works too: set `Mail:Host` (STARTTLS on port 587).

## Layout

```text
src/
  PokemonInHome.Domain/           The rules of the game. Plain C#, no packages.
    Encounters/ Pokemon/ Pokedex/ Trades/ Battles/ Feed/ Sightings/ Players/ Species/
  PokemonInHome.Application/      The use cases: one folder for each, and the event handlers.
    Pipeline/                     Logging → Validation → SaveChanges, around each command
    Events/                       IInTransactionHandler, IOutboxHandler, and their registration
  PokemonInHome.Infrastructure/   EF Core mappings and migrations, the event interceptor, the outbox, Identity, the cache
    Jobs/                         The base of the background jobs: a round, a pause, and a failure that never stops them
  PokemonInHome.Api/              Endpoints, HTTP contracts, sign-in, the SignalR hub
  PokemonInHome.ServiceDefaults/  OpenTelemetry and health endpoints
  PokemonInHome.AppHost/          Aspire, for development
tests/
  Domain.Tests                    Rules of the game, without a database
  Architecture.Tests              The rules below
  Api.Tests                       The real app over HTTP and WebSockets, with Postgres, Redis, S3 storage and a mail server in containers
client/src/
  lib/game/game.svelte.ts         The whole game as one state machine: walk, bump, throw, catch, and every lost connection
  lib/game/                       The world: the map, the walk, the light and the drawings. Plain canvas, no game engine
  lib/encounters.ts               What to do when an answer is lost. It never throws twice for one ball
  lib/live.ts                     The SignalR connection. The game works without it, only the news comes later
  routes/card/                    Says if a shared card is real. Works without an account
mobile/
  PokemonInHome.Mobile.Core       What the app knows without a screen: the API, the session, the rules of a battle
  PokemonInHome.Mobile            The screens, .NET MAUI for Android
tools/FetchSpecies.cs             Made the species data. The game never calls PokeAPI.
deploy/                           Dockerfile (API with the client, and the migration bundle) and compose
```

## Two kinds of domain event

An aggregate raises an event with `Raise(...)`. `DomainEventInterceptor` takes it from there, before EF saves:

```text
SaveChangesAsync → interceptor: run the in-transaction handlers, again for the events that they raise (10 rounds at most)
                 → add an outbox row for each IOutboxEvent
                 → EF saves everything in one transaction → commit
OutboxProcessor  → run the outbox handlers, with retries
```

| | In-transaction | Outbox |
|---|---|---|
| Interface | `IInTransactionHandler<T>` | `IOutboxHandler<T>`, and the event is an `IOutboxEvent` |
| Use it for | changes that must happen together: add the caught Pokémon, mark the Pokédex, swap owners | work after the commit: clear a cache, send a SignalR message |
| When it fails | everything rolls back | only that message tries again; the change stays |
| May change aggregates | yes | no |
| Can run two times | no | yes, so make it idempotent |

One event can have both. `TradeAccepted` swaps the owners, marks both Pokédexes and cancels conflicting offers in the transaction. After the commit it clears two cached Pokédexes and tells both players.

The processor starts right after a commit (`OutboxSignal`), and also looks each second, for messages of the other instances. A failed message waits 2, 4, 8 seconds and so on, up to 5 minutes. After 10 attempts, about 13 minutes, it stays in `outbox_messages` with its `last_error`. Events are stored by class name as JSON: add properties, but do not rename or remove them.

## Regions, places and legends

- A trainer chooses a **hometown** (Kanto, Johto or Hoenn). `POST /api/encounters` takes a place, and gives only species of the current region that live there. Strong Pokémon are in the `Sea`, the deep water.
- `GET /api/passport` has the trainer ID and the open regions. When **more than half of the species of each open region** is caught, `POST /api/passport/travel` can open one more. The way back is always free.
- `GET /api/passport/record` has the first day, all catches (also of Pokémon that were released or given away), shinies, legends and trades. The client draws the trainer card with it, a picture to save.
- `GET /api/pokedex` has the numbers for all 386 species and for each region.
- **Legends have no place.** They come near when a trainer caught enough different species of the region (Kanto: one for each 25). `GET /api/encounters/legend` says if one is near, and not which one. `POST /api/encounters/legend` meets it. After that, only luck brings one: each meeting has a chance of 1 in 200 for each legend that is earned and not caught, and it stays for 5 meetings. No clock promises one.

## Rare Pokémon

The capture rate is the weight in the draw, so species that are hard to catch are also hard to meet. A species with a rate of 45 or less is rare. Each meeting in a row **in the same place** makes the rare ones there heavier, up to six times after five meetings. A rare one, another place or 30 minutes away starts it again. The last meetings of the player give the number, so nothing extra is saved.

## Shiny Pokémon

The server rolls it at the start of an encounter, 1 in 256 (`EncounterRules.ShinyChance`). A shiny has other colors and no other advantage. It stays shiny after a gift or a trade, each owner gets a mark in the Pokédex (`hasShiny`), and friends read about it in the feed.

## Cards that can be checked

Anybody can draw a picture, so a picture proves nothing. `POST /api/pokemon/{id}/card` gives the owner a code of 10 characters for the picture. `GET /api/cards/{code}` needs **no account** and says what the server knows: species, level, shiny, who caught it and when, and if it is still with that trainer. It has no nickname and no name of a later owner. Without the first call, nobody outside can read about a Pokémon.

## Friends, feed and who is online

- `POST /api/friends` asks a trainer, by name or by the 8-digit trainer ID. When they asked first, it is the yes. Trades, gifts and battles work **only between friends** (`409 friend.needed`).
- `GET /api/gifts` has the last 20 Pokémon that friends gave to me in 30 days. The client shows each one wrapped until it is opened, and remembers that on the device.
- `GET /api/feed` has the news of a trainer and their friends: trades, gifts, battles, caught legends and new regions. The handlers write it in the transaction of the change.
- **A battle needs an opponent who is online.** Online means that the app has an open SignalR connection. `Presence` keeps one row for each connection in Postgres and refreshes it every 30 seconds, so the rows of a crashed server end after 90 seconds. There are no positions and no avatars: the server knows only online or not.

## Chat

- `POST /api/friends/{trainerName}/messages` writes to a friend and `POST /api/groups/{id}/messages` to a group: a text of up to 300 characters, one of my Pokémon, or both. The Pokémon comes from the server each time as it is now, so nobody can fake one.
- `GET` on the same paths reads the last 30 days, newest first. `GET /api/chats` lists all chats with their last message, so the device can mark the new ones. The live message `ChatChanged` says when to read again.
- **Groups** have at most 20 trainers. Members invite their own friends, and nobody is in a group before they say yes. The first member can remove others.
- **Block** (`/api/blocks`) ends the friendship, refuses new questions with the answer for "nobody", and hides the words of that trainer in groups. **Report** (`POST /api/messages/{id}/report`) keeps a row in `message_reports`, and a reported message stays when everybody left the group. The staff reads them in the admin client.
- At most 20 messages in a minute for each trainer.

## Staff

The client in `admin/` is for the people who run the game: reports, suspensions, deleted accounts and the staff itself. In development, sign in at `http://admin.localhost:5174` with `Staff:AdminEmail` and `Staff:AdminPassword` from `appsettings.Development.json`.

- **A staff account is not a player.** It cannot play, and a player gets a 403 for everything under `/api/admin`. One email has one account, so staff who also play need two emails.
- **Roles (RBAC):** each endpoint asks for a `Permission`, and `StaffRules.May` says which role has it. A new role changes only that method.

  | | Moderator | Admin |
  | --- | --- | --- |
  | `HandleReports` | yes | yes |
  | `SuspendPlayers` | 7 days at most | also for ever |
  | `DeletePlayers`, and seeing emails | | yes |
  | `ManageStaff` | | yes |

- **Attributes (ABAC):** some answers depend on the request and not only on the role. `StaffRules.MaySuspendUntil` looks at the length of a suspension, also of the one that it would replace. Such rules are in the handler, because only there the data is known.
- **A suspension** ends all sessions: a browser within a minute, an app within 15 minutes. The player reads the reason at the next sign-in.
- **The first admin** comes from `Staff:AdminEmail` and `Staff:AdminPassword`, only while there is no admin.
- The log has one line for each action, with who did it (`StaffLog`).

## Deleting an account

`POST /api/auth/account/delete` with the password, or an admin does it. The email, password, chats, friends, news and Pokédex are deleted, open battles are lost, and the Pokémon are free. Pokémon that went to others stay there. The row in `players` stays without a name (`Deleted_12345678`), because the battles, trades and Pokémon of others point to it. Words with an open report stay until a moderator closes it. A backup still has the account until it is 14 days old, or 60 at the other provider.

## Battles

A player challenges a friend who is online with 1 to 3 Pokémon, and the other one answers with a team. Both choose an action in secret, and the turn runs when both chose: switches first, then attacks by speed. All rules are plain C# in `Battle` and `BattleRules`.

- Everyone fights at level 50, so a Pokémon that was caught at level 2 has a chance. IVs, stats and types decide.
- **A nature** comes with the wild Pokémon and stays: 10% more of one stat and 10% less of another. HP never changes. Natures that give and take the same stat change nothing.
- **Three attacks** go into a battle. The owner chooses them in the box from six (seven with a second type), and everything follows from the types, so there is no list for each species (`MoveRules`):

  | Attack | Type | Power | Hits | |
  | --- | --- | --- | --- | --- |
  | `Quick` | Normal | 40 | always | goes first |
  | `Primary`, `Secondary` | its own | 80 | 90% | |
  | `Heavy` | its first | 120 | 70% | |
  | `Cover` | the one that beats most of what beats this Pokémon | 70 | always | |
  | `Slow` | its first | 50 | always | half the speed for the other one, until it goes out |
  | `Heal` | | | always | half of the HP, two times in a battle |

  The opponent never gets the list. A change in the box counts for the next battle.
- **`Auto`** lets the server choose: the quick attack when that surely ends it, a rest below a third of the HP, else the attack that does the most to the one on the other side. It never switches.
- **A Pokémon in a battle cannot leave its owner:** a trade, a gift or a release gets `409 pokemon.in_battle`. An open trade offer stays open and works again after the battle.
- A turn takes at most 60 seconds, and a challenge 5 minutes. `BattleReferee` ends the late ones: the player who chose wins.
- Both players choose at the same moment, and that is normal, so the turn locks the battle row. With only the row version, one of them would get a 409.

## Importing sightings

`POST /api/sightings/imports` takes a CSV file of up to 2 GB (`species,latitude,longitude,seen_at`) and answers **202 Accepted** with the address of its progress. `GET /api/sightings` then shows how rare each species is.

```text
upload → S3 storage, in parts → SightingReader → Channel (2 batches) → COPY into Postgres
```

- **One batch is one transaction:** the rows, the counts and the position in the file. After a crash the import continues at that position, so no row is lost or counted two times.
- **The channel is bounded.** When Postgres is slow, the parser waits, and memory stays small.
- **The parser allocates nothing for a line:** it reads the bytes with `Span`, takes its arrays from `ArrayPool`, and finds the species in a `FrozenDictionary`. Use these only in a hot loop like this one, and measure first.
- **The same file counts one time.** Its SHA-256 is unique.
- Only the players in `Sightings:Importers` can upload.
- **The storage is [RustFS](https://github.com/rustfs/rustfs)** (Apache 2.0) in the containers here. The app speaks plain S3, so a different server needs only other `S3` settings. Without it the game still runs, but uploads fail and dark shapes stand in for the pictures.

Measured with 10 million rows (466 MB) in the containers of `deploy/compose.yaml`, all on one PC: 5 seconds for the upload, 39 seconds for the import with a `kill -9` at 40%, about 150 MB of memory for the API, and exact counts.

## Pictures

`GET /api/sprites/animated/back/shiny/25.gif` reads the picture from the S3 storage. A picture that is not there yet comes from the [PokeAPI repository](https://github.com/PokeAPI/sprites) one time, and stays. With `S3:DownloadSprites` a background job fetches all missing ones after the start (3,088 for 386 species), four at a time, so players never wait for the internet. It is on in the AppHost and in `deploy/compose.yaml`. It never replaces a picture that is there. After a refusal it stops, and continues 10 minutes later. The bucket is private and needs no presigned URLs: everybody may see a picture, and one address that never changes lets the browser keep it for 30 days. The pictures belong to Nintendo, so replace them before a public release: put your own under the same names in `sprites/`.

## Rules

The architecture tests check most of these.

- **Dependencies point inward:** Api → Infrastructure → Application → Domain.
- **The `DbContext` is the unit of work and the repository.** Handlers use it directly. There is no wrapper.
- **Only the pipeline saves,** one time, after a success. A handler that refuses changes nothing.
- **A command changes one aggregate.** Only in-transaction handlers change others.
- **Concurrency:** each aggregate has a `uint RowVersion` (`IsRowVersion()`, Postgres `xmin`). Two changes at the same time give one success and one 409. A rule about more than one aggregate locks the rows first (`IRowLocks`): an offer cannot appear while a trade commits, and two requests cannot give away the last two Pokémon.
- **Refusals are values:** `Result<T>` with an `Error`. Exceptions are for bugs and conflicts.
- **The player is part of each lookup.** The encounter, Pokémon or trade of somebody else is a 404.
- **The cache holds only what can be old for a moment:** the species and the Pokédex. Never ownership or trades. The game works without Redis, except for live messages.
- **No MediatR, MassTransit, AutoMapper, Scrutor or FluentAssertions.** Logging uses `[LoggerMessage]`.

## Add a use case

1. Domain: a method on the aggregate that returns `Result<T>`, with a test. Raise an event when others must react.
2. Application: a folder `<Feature>/<UseCase>/` with the command or query, its handler (`internal sealed`), and a validator when the input needs one.
3. Event handlers go in `<Feature>/On<Event>/`.
4. One line for each in `<Feature>Feature.cs`.
5. Api: an endpoint in `Endpoints/<Feature>/`, mapped in `ApiEndpoints.cs`.
6. When the model changes:

```bash
dotnet ef migrations add <Name> --project src/PokemonInHome.Infrastructure --startup-project src/PokemonInHome.Infrastructure --output-dir Persistence/Migrations
```

## Put it on a server

You need a server with Docker and `openssl`, and a domain with an `A` record to it, and one more for `admin.` in front of it. Open only ports 22, 80 and 443.

```bash
sh deploy/setup.sh yourgame.com   # makes deploy/.env with new secrets
# Keep a copy of deploy/.env in a password manager. Then fill in MAIL_* and OFFSITE_* there.
docker compose -f deploy/compose.yaml --env-file deploy/.env build --pull
docker compose -f deploy/compose.yaml --env-file deploy/.env up --detach
```

For a new version: `git pull`, then the last two commands again. They also fetch security fixes, so run them each month. The migrations run before the new API starts.

- **Caddy** is the only part that the internet can reach. It gets the HTTPS certificates by itself.
- **Staff**: sign in at `https://admin.yourgame.com` with `ADMIN_EMAIL` and `ADMIN_PASSWORD` from `deploy/.env`, and change the password there.
- **Sign-in keys** are encrypted with `SIGN_IN_KEY`. A new one signs everybody out.
- **Storage**: the game has a key that can use only its own bucket.
- **Backups**: an encrypted copy each day, for 14 days. A copy on the same server is lost together with it, so set `OFFSITE_*` to a private bucket at another provider and `COMPOSE_PROFILES=offsite`. Old copies there go away after 60 days.
- **Restore**: `sh deploy/restore.sh` lists the copies, and `sh deploy/restore.sh <file>` puts one back. Try it before you need it.

Do not add an `AAAA` record yet: Docker hides the addresses of IPv6 visitors, so all of them would share one sign-in limit.

## Before production

- [ ] Fill in `MAIL_*`. Without it nobody can replace a forgotten password. A personal Gmail account sends at most 500 emails a day.
- [ ] Turn on `OFFSITE_*`, and restore one backup as a test.
- [ ] Limit the container logs (`max-size` in `/etc/docker/daemon.json`), or they fill the disk.
- [ ] Alert on dead letters: `processed_at IS NULL AND attempts >= 10`. Delete processed rows after some days.
- [ ] Watch `https://yourgame.com/health/ready` from outside, and set `OTEL_EXPORTER_OTLP_ENDPOINT`.
- [ ] Replace the pictures of the Pokémon. They belong to Nintendo.
