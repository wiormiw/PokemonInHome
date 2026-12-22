# Client plan

Web and mobile client in SvelteKit, in `client/`. Status: steps 1 and 2 of the order below are built, and from steps 3 and 4 the friends list and the battle room, on `prototype.html`.

## The idea

**You walk through a region and bump into Pokémon.** Nothing appears because a timer ended. Something moves in the grass, in the water or in the dark, you walk into it, and then you see who it is.

- **Touch or hold** the place where you want to go. The way goes around trees. Arrow keys and WASD work too.
- **"Follow the nearest sound"** walks for you, for two minutes on the bus and for players who cannot steer.
- The panel says where the next sound is, and how many of this place you caught: "2 of 34 caught". That is the reason to go somewhere else.

**Waiting stays inside the world:**

| Wait | What the player sees |
| --- | --- |
| Opening the app | The scene is drawn by code, so it is there at once: "Ready for an adventure?" |
| The next Pokémon | A walk. This is the waiting time of the server, and it feels like looking |
| The answer at a bump | "Wait. Something is in the grass." It moves more, and the words change |
| Throw | The ball shakes until the server answers. A slow answer is a longer fight |
| The other player in a battle | Their Pokémon shuffles and looks around. A fuse burns down for the 60 seconds |

After about 10 seconds the game says honestly that the connection is slow. After a failure it says what happened to the Pokémon, and gives one button.

## Regions and places

A trainer chooses a hometown: Kanto, Johto or Hoenn. Each region has its own map, colors and species (151, 100 and 135).

| Place | What moves | Levels |
| --- | --- | --- |
| Meadow, Town | Tall grass, hedges | 2 to 20 |
| Forest, Shore | Ferns, rings in the shallow water | 5 to 25 |
| Mountain | Loose stones | 10 to 35 |
| Cave | Eyes in the dark | 15 to 40 |
| Deep water | Big shadows and fins | 25 to 50 |

- **Deep water:** walk on from the shallow water and you sit in a little boat. No item is needed. The levels are the danger.
- **Cave:** a dark mouth in the mountain. You go in, and it is a map of its own with only the light of your lamp. Daylight falls in at the way out, and a **Way out** button walks there.
- **Trainer:** after signing up everybody stands in front of the wardrobe: a slim or a broad body, skin, eyes, hair, hat, top, trousers, shoes and their colors. "Change" in the passport opens it again. Friends see the look in their list and in the battle room. Who did not choose gets a look from their trainer ID.
- **Trainer card:** from the passport. One picture with the face, the stamps, the team of the last battle and the numbers: catches, Pokédex, shinies, legends, battles, trades and friends. It can be saved. It has no code, so it is a souvenir and proves nothing.
- **Passport:** trainer ID, name, hometown and one stamp for each region. When more than half of each open region is caught, one more can be opened. The way back is free.
- **Pokédex:** one for each region, and "World" for all 386.

## Legends

They have no place on the map, and no species list tells where to look. The player earns them with different species of the region.

1. The sky turns dark in the middle of a walk, all sounds stop, and lights show a way.
2. At the last light there is a shadow. Then it shows itself, at level 50.
3. One that gets away comes near again after an hour.

## Rare ones: stay

A species with a capture rate of 45 or less is rare. Each meeting in the same place without a rare one makes the rare ones there likelier, up to six times after five meetings. Then about every second one is rare in most places. A rare one, another place or half an hour away starts the wait again. The panel says "Stay here, the shy ones come closer". So the map has a second reason: move on for new species, or stay for a rare one.

## Shiny Pokémon

1 in 256, decided by the server at the bump, for legends too. Stars around it, other colors, a star in the Pokédex and on the saved picture, and news for friends. It stays shiny after a gift or a trade.

## Friends instead of avatars

No other players walk on the map. That would need positions many times a second for everybody, and the server knows only online or not.

- **Ask** somebody by name or by the trainer ID from the passport.
- **Friends** has the known trainers, who is online, and open questions. Trades, gifts and battles work only with them.
- **News** is the feed: who caught a legend, traded, gave, won, or came to a new region.
- **Battle room:** a battle needs a friend who is online. When they say yes, both land in an old hall, wherever they were. After it, both are back at the same spot.

## Chat

- From Friends: **Talk** with a friend or in a small group. Text on one line, no pictures and no links that open.
- **Show a Pokémon** puts one from the box in the chat. The client draws it from the server's data, so what you see is what the trainer owns now. A picture can be fake, this cannot.
- A yellow square on Friends means a new message. The server sends `ChatChanged`, the client reads `GET /api/chats` and compares the last message with the last one that it showed.
- When the connection drops, the words stay in the field. The client then looks if the message arrived, so nobody says the same thing two times. A message that arrives while I choose a Pokémon waits and does not close the list.
- **Report** is under each message of somebody else, and **Block** is one tap away in each chat. After a block, the words of that trainer are gone from groups too, and Friends shows the way back.

## Time and maps

- **Light:** the clock of the device decides (`new Date().getHours()`). It already follows the time zone, so no location permission is needed. The server stays on UTC and does not use the time of day for any rule. A wrong clock changes only the colors.
- **Maps:** the client builds them from a fixed seed. A region of 96 x 64 tiles takes 1 to 10 ms in plain JavaScript. A test map of 1216 x 1024 tiles took about 250 ms. So no WebAssembly. If maps get that big, a Web Worker is the first step.
- **Spots:** the client places them and grows them again. The server gets only the place, chooses the species, and allows one search in 3 seconds. Somebody who cheats saves steps, not luck.

## Coming back

The device keeps the spot on the map (`localStorage`), so a closed tab opens again at the same place. The server knows the region, and a meeting for 5 minutes. On a new device the walk starts at home. A kept spot that is not free any more, after a new version of a map, also starts at home.

## The look

- One pixel world. It has four lights: dawn, day, dusk and night, by the clock of the player.
- The scene has all the color. Around it there are only dark panels and one yellow button for the main action.
- Jersey 25 for names and big words, Atkinson Hyperlegible Next for everything that is read. Both are free (OFL).
- Words are short and a little playful, and never blame the player.

## Screens

The map is the first screen. **Passport**, **Box**, **Pokédex** and **Friends** open over it from the bottom.

Nothing covers the trainer. The place and its count are a small sign in the corner. Words are a bubble over the head of the trainer, and go away when they are read. The menu is a row of pixel icons, with a yellow square when there is news. The compass points to the nearest sound, or to the lights of a legend, and a tap goes there. On a keyboard: P, B, K, F, L (battle log), T (trades) and N (news) for the screens, C for the compass, O for the way out of the cave. At the edge of the map the camera goes on, so the trainer stays between the sign and the menu.

1. **Map:** walk, bump, throw, catch. Each place has its own scene for the encounter.
2. **Catch card:** the Pokémon in the light in which it was caught. The frame tells the kind: green for a common one, silver for a rare one, gold for a legend, five colors for a shiny one. Trainer name, trainer ID and a code are on it. "Save picture" gives an image of 1080 x 1350 to share. **The proof is not the picture but the code:** `/card/{code}` in the client opens without an account and shows what the server knows. A wrong code says "Not from this game".
3. **Passport:** who I am, my stamps, and the way to another region.
4. **Box:** a small garden where every caught Pokémon lives, newest first, also many of one species. One of them has its nature, its three attacks, nickname, gift, trade and release. Release and gift ask first, because they are final. A gift that arrives is wrapped, with the name of the friend on it, and comes before the box, so the box does not tell what is in it. The last one cannot leave.
5. **Pokédex:** one place for each species: number, shadow when seen, color when caught.
6. **Friends:** known trainers, questions, news. A gift, trade or challenge that arrives live shows up on any screen.
7. **Trades:** from a friend, also when they are not online: first one of theirs, then one of mine, then both side by side. An offer for me shows the same two cards before the yes, because a trade is final. What is new for the Pokédex says so.
8. **Battle room:** both trainers and one Pokémon on each side, the three attacks that I chose in the box and a switch. Slow shows beside the HP. The turn plays back step by step from `lastTurn`. **Auto** plays on by itself until I take over.
9. **Sign in:** a small panel over the living scene, after "Let's go". Then the hometown.

On a desktop the world fills the window and the controls stay in one narrow column.

## Rules for the build

- Only the server decides. The ball never shows a result before the answer.
- After a lost throw, ask `GET /api/encounters/active` and then the collection. Never throw again without asking: the first throw may have counted.
- Everything works with buttons and keyboard. Gestures are extra.
- With "reduce motion" on, the scene stands still and the words carry the story.
- The scene stops when it is not visible, to save the battery.
- Sprites come from one place in the code, so they can be replaced.

## Order

1. Map, encounter, catch card, sign in and hometown. Playable on the web. **Done.**
2. Passport, box, Pokédex, live messages. **Done.**
3. Friends, news, gifts, trades and chat. **Done.**
4. Battle room. **Done.**
5. Email confirmation, a forgotten password, and a new password in the passport. **Done.**
6. Before it goes on a server for everybody: the rest of "Before production" in the README.
7. Mobile app from the same code.

## Open

- **Sprites:** they belong to Nintendo. The server keeps copies from the PokeAPI repository in its own storage, and that does not change whose they are. A public release or an app store can bring a takedown. Original creatures would solve it, and would fit the wish to go a different way later.
- Sound: not planned yet.
