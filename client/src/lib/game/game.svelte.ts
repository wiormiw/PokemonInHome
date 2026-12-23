import { type Effect, stepOn } from './effects.ts';
import { keepVolume, Radio, readVolume, type Volume } from './radio.ts';
import { tuneOf } from './song.ts';
import type { Craft } from './voyage.ts';
import { api, ApiError, type Battle, type BattleRecord, type BattleSummary, type Card, type Chats, type Encounter, explain, type Friend, type Gift, type Passport, type Pokedex, post, type Species, type TradePokemon, type TrainerLook, type Trades } from '#lib/api.ts';
import { EVERYTHING, gather, type Part, TOUCHES } from '#lib/ask.ts';
import { newsOf } from '#lib/battles.ts';
import { isNewer } from '#lib/chats.ts';
import { active, look, settle, type Throw, throwBall } from '#lib/encounters.ts';
import { listen } from '#lib/live.ts';
import { type Prize, printOf } from './card.ts';
import { isRare } from './kinds.ts';
import { type Land, makeCave, makeLand, type Place, type Region, REGION_WORDS, type Spot } from './land.ts';
import { type Time, timeNow } from './light.ts';
import { MapView } from './mapview.ts';
import { calm, move, pick, sleep } from './pixels.ts';
import { Scene } from './scene.ts';
import { loadSprite } from './sprites.ts';
import { lookOf } from './trainer.ts';
import { compass, TILE, Walk, type Way } from './walk.ts';

const FRIENDLY = ['friends', 'battles', 'trades', 'gifts', 'blocks'] as const;
type Mode = 'start' | 'walk' | 'bump' | 'meet' | 'still' | 'lost' | 'battle';
type Dialog = 'sign' | 'card' | 'passport' | 'box' | 'pokedex' | 'friends' | 'battles' | 'look' | 'trades' | 'gifts' | 'chat' | 'news' | 'trainer';
/** News from other people. A press on it opens the page that it is about. It goes away when it `isOld`: somebody answered or read it already. */
type Popup = { words: string; to?: Dialog; deal?: { who?: string; id?: string }; isOld?: () => boolean };
type Foe = Encounter & { name: string; isLegend: boolean; isRare: boolean };
type Stage = { world: HTMLElement; map: HTMLCanvasElement; back: HTMLCanvasElement; front: HTMLCanvasElement; wild: HTMLImageElement; ball: HTMLElement; bubble: HTMLElement };
/**
 * What stays on the device. Everything else comes from the server. `known` is the last Pokémon that was met, `opened` has the gifts,
 * and `read` has the last message of each chat that was on the screen.
 * shortcut: on another device a gift of the last 30 days is wrapped once more and each chat is new, keep it on the server when that bothers somebody
 */
type Kept = { region: Region; dark: boolean; tile: [number, number]; known?: string; opened?: string[]; read?: Record<string, string> };

/** Milliseconds from the map to a Pokémon. */
const CAMERA = 700;

const PLACES: Record<Place, { name: string; hides: string; stopped: string; news?: string }> = {
	Meadow: { name: 'Meadow', hides: 'the grass', stopped: 'in the meadow' },
	Forest: { name: 'Forest', hides: 'the ferns', stopped: 'in the forest' },
	Shore: { name: 'Shore', hides: 'the shallow water', stopped: 'at the shore' },
	Sea: { name: 'Deep water', hides: 'the deep water', stopped: 'out on the deep water', news: 'You took the little boat. The strong ones live out here' },
	Mountain: { name: 'Mountain', hides: 'the loose stones', stopped: 'up in the mountain' },
	Cave: { name: 'Cave', hides: 'the dark', stopped: 'down in the cave', news: 'Only your lamp is on. Look for eyes' },
	Town: { name: 'Town', hides: 'the hedge', stopped: 'in town' }
};
const WAITING: [number, string][] = [
	[1800, 'It has not noticed you yet'],
	[4500, 'It is moving around in there'],
	[8000, 'Stay very still'],
	[11500, 'Your connection is slow, but it is still there']
];
const GROWS_AGAIN = 10_000;

/** The nickname, or the name of the kind. */
export const called = (game: Game, one: TradePokemon) => one.nickname ?? game.species.get(one.speciesId)?.name ?? 'Pokémon';

/** The whole game on one screen: walk, bump, throw, catch. Only the server decides, and waiting stays inside the world. */
export class Game {
	mode = $state<Mode>('start');
	head = $state('Ready for an adventure?');
	line = $state('Three regions, 386 Pokémon, and a few that nobody can look for');
	/** The text of the yellow button, and of the quiet one. Empty means no button. */
	go = $state("Let's go");
	second = $state('');
	onMap = $state(false);
	private readonly radio = new Radio(() => tuneOf({ place: this.here, isInCave: this.inCave, isInBattle: !!this.fight && !this.isDecided, isBumping: this.mode === 'bump', isOmen: this.drama === 'omen' || (this.onMap && this.lights), isCaught: this.drama === 'joy', foe: typeof this.drama === 'string' ? undefined : this.drama }));
	/** The battle on the screen has its end, and the player still reads it. */
	private isDecided = false;
	/** What the music is about, more than the place: a legend that comes, or the Pokémon that stands there. */
	private drama?: 'omen' | 'joy' | Foe;
	volume = $state.raw(readVolume());
	/** How many of the kind that stands there are in the box. */
	inBox = $state(0);
	/** On the way to another region. */
	voyage = $state.raw<{ to: Region; by: Craft; done: () => void }>();
	inCave = $state(false);
	/** The sign in the corner of the map. */
	place = $state({ name: '', count: '' });
	/** Where the compass points: an angle, and the same as a word. Nothing when it is quiet. */
	bearing = $state<number>();
	toward = $state('');
	close = $state(false);
	lights = $state(false);
	/** Runs until the player presses again. Shift turns it around while it is down. */
	running = $state(false);
	private shift = false;
	/** The trainer walks alone, into the cave or out of it. */
	private strolls = false;
	private gifts = $state.raw<Gift[]>([]);
	private opened = $state.raw<string[]>([]);
	/** The gifts that are still wrapped, the oldest first. */
	wrapped = $derived(this.gifts.filter((one) => !this.opened.includes(one.id)).reverse());
	/** The gifts, messages and invites that the player heard about. */
	private readonly told = new Set<string>();
	dialog = $state<Dialog | null>(null);
	/** What the sign-in screen starts with. */
	newcomer = true;
	passport = $state.raw<Passport>();
	pokedex = $state.raw<Pokedex>();
	species = $state.raw(new Map<number, Species>());
	friends = $state.raw<Friend[]>([]);
	/** The challenges and the battle that are open. */
	battles = $state.raw<BattleSummary[]>([]);
	record = $state.raw<BattleRecord>();
	trades = $state.raw<Trades>();
	chats = $state.raw<Chats>();
	/** The trainers that I blocked. */
	blocked = $state.raw<string[]>([]);
	private read = $state.raw<Record<string, string>>({});
	/** The chats with a new message: the name of a friend, or the id of a group. */
	unread = $derived(new Set([...(this.chats?.friends ?? []).map((one) => [one.trainerName, one.isLastMine ? undefined : one.lastMessageId]), ...(this.chats?.groups ?? []).map((one) => [one.id, one.isLastMine ? undefined : one.lastMessageId])].flatMap(([key, last]) => (isNewer(last, this.read[key!]) ? [key!] : []))));
	invites = $derived(this.chats?.groups.filter((one) => one.isInvite) ?? []);
	/** These go up when somebody wrote, or did something that is news. */
	chatNews = $state(0);
	feedNews = $state(0);
	boxNews = $state(0);
	/** The battle that I asked for, until there is an answer. */
	asked?: string;
	/** They wait here in a meeting or a battle, and the first one is on the screen. */
	popups = $state.raw<Popup[]>([]);
	private boxTimer?: ReturnType<typeof setTimeout>;
	/** What the trade screen starts with: a friend for a new trade, or an open one. The chat starts with a friend or the id of a group. */
	deal: { who?: string; id?: string } = {};
	/** The battle on the screen. */
	fight = $state<string>();
	/** Goes up when something happened in a battle. */
	battleNews = $state(0);
	/** The challenges that wait for me. */
	calls = $derived(this.battles.filter((one) => one.state === 'Pending' && one.opponent === this.passport?.trainerName));
	/** The trades that wait for me. */
	offers = $derived(this.trades?.open.filter((one) => one.recipient === this.passport?.trainerName) ?? []);
	prize = $state.raw<Prize>();
	/** The color of words that stand on the scene. */
	ink = $state('#eaf4f0');

	private stage!: Stage;
	private view!: MapView;
	scene!: Scene;
	private readonly lands = new Map<string, Land>();
	private readonly seen = new Set<number>();
	private readonly caught = new Set<number>();
	private loaded!: Promise<boolean>;
	private waiting?: Encounter;
	private wildWidth = 0;
	private foe?: Foe;
	private known?: string;
	private throws = 0;
	/** Goes up with each new thing that the player does, so a late answer knows that it is late. */
	private trip = 0;
	private retry = () => {};
	private here?: Place;
	/** Seconds until the words over the trainer go away. */
	private quietIn = 0;
	private needleIn = 0;
	private heard?: Spot;
	private stayed = { place: '' as Place | '', times: 0 };
	private finger?: { x: number; y: number };
	private lookAgain = 0;
	private time: Time = timeNow();
	private hangUp?: () => void;
	/** Goes up with each question about the passport, so an old answer does not win over a newer one. */
	private reading = 0;
	private meeting = 0;
	private readonly turns = { friends: 0, battles: 0, trades: 0, gifts: 0, blocks: 0 };
	private listening = 0;
	/** The battle that the player saw to its end. */
	private fought?: string;

	private get walk() {
		return this.view.walk;
	}

	get wild() {
		return this.stage.wild;
	}

	// ---------- Start ----------

	/** Draws the world at once, before any answer of the server. */
	mount(stage: Stage) {
		this.stage = stage;
		this.scene = new Scene(stage.back, stage.front);
		this.view = new MapView(stage.map, new Walk(this.land('Kanto', false)));
		this.view.show(this.walk, this.time);
		stage.map.hidden = true;
		this.paintScene('Meadow');
		this.resize();
		void this.open();
	}

	/** Asks who is here while the player reads the first words. */
	private async open() {
		this.loaded = this.load();
		const known = await this.loaded.catch(() => false);
		if (!known || this.mode !== 'start') return;
		this.say(`Good to see you, ${this.passport!.trainerName}`, `You stopped in ${this.passport!.region}, ${PLACES[this.walk.tile.place].stopped}`);
		this.go = 'Go on';
	}

	/** False when nobody is signed in. */
	private async load(): Promise<boolean> {
		try {
			const [passport, species, pokedex, waiting] = await Promise.all([api<Passport>('/passport'), api<Species[]>('/species'), api<Pokedex>('/pokedex'), active()]);
			this.passport = passport;
			this.view.look = lookOf(passport);
			this.pokedex = pokedex;
			this.species = new Map(species.map((one) => [one.id, one]));
			this.seen.clear();
			this.caught.clear();
			this.learn();
			this.hangUp?.();
			this.hangUp = listen({
				PokedexChanged: this.boxMoved,
				GiftReceived: () => this.need(...TOUCHES.GiftReceived),
				FriendsChanged: () => this.need(...TOUCHES.FriendsChanged),
				BattleChallenged: (id) => {
					this.need(...TOUCHES.BattleChallenged);
					void this.hearAnswer(id).catch(() => {});
				},
				BattleChanged: this.battleMoved,
				TradeOffered: () => this.need(...TOUCHES.TradeOffered),
				TradeCompleted: () => this.need(...TOUCHES.TradeCompleted),
				TradeClosed: () => this.need(...TOUCHES.TradeClosed),
				ChatChanged: this.chatMoved,
				FeedChanged: this.newsMoved
			}, () => {
				// Nobody knows what was said while the line was down.
				this.need(...EVERYTHING);
				this.battleMoved();
				this.chatMoved();
				this.newsMoved();
				this.boxNews++;
			});
			const kept = this.kept();
			this.opened = kept?.opened ?? [];
			this.read = kept?.read ?? {};
			this.need(...EVERYTHING.filter((one) => one !== 'me'));
			this.known = kept?.known;
			this.waiting = waiting?.id === this.known ? undefined : waiting;
			const same = kept?.region === passport.region;
			this.enterLand(passport.region, same && kept!.dark, same ? kept!.tile : undefined);
			return true;
		} catch (error) {
			if (error instanceof ApiError && error.status === 401) return false;
			throw error;
		}
	}

	/** From the start menu. The passport of somebody who is not signed in is not there, and `begin` asks for it. */
	enter(isNew: boolean) {
		this.newcomer = isNew;
		void this.begin();
	}

	/** Back to the start menu. The trainer waits on the same tile. */
	async pause() {
		if (this.mode !== 'walk' || this.dialog) return;
		this.save();
		this.hold();
		this.say('');
		await this.wipe(true, 220);
		this.onMap = false;
		this.stage.map.hidden = true;
		this.waiting = undefined;
		this.paintScene('Meadow');
		this.mode = 'start';
		this.say('Take your time', `You stopped in ${this.passport!.region}, ${PLACES[this.walk.tile.place].stopped}`);
		this.show('Go on');
		await this.wipe(false, 260);
	}

	/** Steps are never two times the same. */
	sound(effect: Effect, isLoose = false) {
		this.radio.sound(effect, isLoose ? 0.88 + Math.random() * 0.24 : 1);
	}

	/** The page goes away. */
	quiet() {
		this.radio.stop();
	}

	/** A browser plays nothing before the first press. */
	wake() {
		this.radio.play(this.volume);
	}

	/** This device remembers it. */
	setVolume(change: Partial<Volume>) {
		this.volume = { ...this.volume, ...change };
		this.radio.set(this.volume);
		keepVolume(this.volume);
	}

	get hasMusic() {
		return !this.volume.isMuted && this.volume.music > 0;
	}

	/** Only the music. The sounds tell what happens, so they stay. */
	tune() {
		this.setVolume(this.hasMusic ? { isMuted: true } : { isMuted: false, music: this.volume.music || 70 });
	}

	private async begin() {
		this.wake();
		this.show('');
		this.say('One moment', 'Looking for your things');
		try {
			if (await this.loaded) {
				if (this.waiting) return this.meetAgain(this.waiting);
				this.trail('You are right where you stopped');
				return this.firstLook();
			}
			this.say('Ready for an adventure?', 'First, who are you?');
			this.show("Let's go");
			this.dialog = 'sign';
		} catch (error) {
			this.lose('Nobody answers', `${explain(error)}. Your Pokémon are safe`, () => {
				this.loaded = this.load();
				void this.begin();
			});
		}
	}

	async signedIn(isNew: boolean) {
		this.dialog = null;
		this.loaded = this.load();
		if (!isNew) return this.begin();
		this.show('');
		this.say('One moment', 'Your house is almost ready');
		try {
			await this.loaded;
			this.trail(`Welcome home to ${this.passport!.region}. Touch the place where you want to go`);
			this.firstLook();
		} catch {
			await this.begin();
		}
	}

	/** Everybody starts in front of the wardrobe one time. */
	private firstLook() {
		if (!this.passport!.look) this.openDialog('look');
	}

	/** The words are for a failure. */
	async signOut() {
		try {
			await post('/auth/logout');
		} catch (error) {
			return `${explain(error)}, so you are still signed in`;
		}
		this.save();
		this.leave('See you soon', 'Everything waits here for you');
		return '';
	}

	/** The account is deleted, so there is nothing to come back to. */
	goodbye() {
		this.leave('Goodbye', 'Your account is gone, and your Pokémon are free. Thank you for playing');
	}

	// ---------- Passport, box and Pokédex ----------

	openDialog(dialog: Dialog, deal: typeof this.deal = {}) {
		if (this.mode !== 'walk' && !(this.mode === 'start' && this.passport)) return;
		this.deal = deal;
		this.stopWalking();
		// Gifts come before the box, or the box would show what is in them.
		this.dialog = dialog === 'box' && this.wrapped.length && this.dialog !== 'gifts' ? 'gifts' : dialog;
	}

	async wear(look: TrainerLook) {
		await api('/passport/look', look, 'PUT');
		this.passport = { ...this.passport!, look };
		this.view.look = look;
	}

	/** Where a dialog goes back to. The start menu opens some of them too. */
	get way() {
		return this.mode === 'start' ? 'Back to the menu' : 'Back to the map';
	}

	/** Also comes from a dialog that closes because another one took its place. */
	closeDialog(dialog: Dialog) {
		if (this.dialog === dialog) this.dialog = null;
	}

	/** The words for a question that failed in a dialog. */
	trouble(error: unknown) {
		if (error instanceof ApiError && error.status === 401) this.forget();
		return explain(error);
	}

	/** What the server knows now about the passport and the Pokédex. */
	async refresh() {
		const mine = ++this.reading;
		const [passport, pokedex] = await Promise.all([api<Passport>('/passport'), api<Pokedex>('/pokedex')]);
		if (mine !== this.reading) return;
		this.passport = passport;
		this.pokedex = pokedex;
		// In a meeting the words still need to know what was new, so then the map reads it later.
		if (this.mode === 'walk') this.learn();
	}

	/** Asks the server again, but only for these parts. */
	readonly need = gather((parts) => {
		if (!this.passport) return;
		// A battle can wait for the end of a meeting, so each answer looks for it.
		if (parts.has('me')) void this.refresh().then(() => this.enterFight()).catch(() => {});
		if (FRIENDLY.some((one) => parts.has(one))) void this.callFriends(parts).catch(() => {});
		if (parts.has('chats')) void this.callChats().catch(() => {});
	});

	private readonly chatMoved = () => {
		this.chatNews++;
		this.need(...TOUCHES.ChatChanged);
	};

	/** Who walks here can hunt on the phone at the same time, and the ball still shakes there. Nobody wants to know the end before it. */
	private readonly boxMoved = () => {
		// The meeting is news too. Its answer would already have the catch, so the last news counts.
		clearTimeout(this.boxTimer);
		this.boxTimer = setTimeout(() => {
			this.need(...TOUCHES.PokedexChanged);
			this.boxNews++;
		}, this.mode === 'walk' ? 3000 : 0);
	};

	private readonly newsMoved = () => {
		this.feedNews++;
	};

	private async callChats() {
		const mine = ++this.listening;
		const chats = await api<Chats>('/chats');
		if (mine !== this.listening) return;
		const lost = this.chats?.groups.find((one) => !one.isInvite && !chats.groups.some(({ id }) => id === one.id));
		this.chats = chats;
		if (lost) {
			this.tell({ words: `You are not in the group ${lost.name} any more` });
			if (this.dialog === 'chat' && this.deal.id === lost.id) this.openDialog('friends');
		}
		this.tell(this.wordNews());
	}

	/** I left it, so that is no news. */
	forgetGroup(id: string) {
		if (this.chats) this.chats = { ...this.chats, groups: this.chats.groups.filter((one) => one.id !== id) };
	}

	/** This message was on the screen, and so were the ones before it. */
	sawChat(key: string, last?: string) {
		if (!isNewer(last, this.read[key])) return;
		this.read = { ...this.read, [key]: last! };
		this.save();
	}

	private readonly battleMoved = () => {
		this.battleNews++;
		// The room asks for its own battle, and the rest is read after it.
		if (!this.fight) this.need(...TOUCHES.BattleChanged);
	};

	/** An answered trade is off the list at once. The next reading brings it back as a closed one. */
	forgetTrade(id: string) {
		if (this.trades) this.trades = { ...this.trades, open: this.trades.open.filter((one) => one.id !== id) };
	}

	/** The friends, their questions, the battles and the trades: the parts that are in the set. */
	private async callFriends(parts: Set<Part>) {
		const mine = this.meeting;
		// Undefined: nobody asked, or a newer question is on its way.
		const ask = async <T>(part: (typeof FRIENDLY)[number]) => {
			if (!parts.has(part)) return;
			const turn = ++this.turns[part];
			const answer = await api<T>(`/${part}`);
			return turn === this.turns[part] ? answer : undefined;
		};
		const [friends, record, trades, gifts, blocked] = await Promise.all([ask<Friend[]>('friends'), ask<BattleRecord>('battles'), ask<Trades>('trades'), ask<Gift[]>('gifts'), ask<string[]>('blocks')]);
		if (mine !== this.meeting) return;
		const known = new Set([...this.calls.map((one) => one.id), ...this.asking().map((one) => one.trainerName), ...this.offers.map((one) => one.id)]);
		// Only a trade that was open a moment ago is news.
		const sent = new Set(this.trades?.open.map((one) => one.id));
		if (friends) {
			this.friends = friends;
			// A friendship ends quietly, but nobody can write in that chat any more.
			if (this.dialog === 'chat' && this.deal.who && !friends.some((one) => one.trainerName === this.deal.who && one.state === 'Friend')) this.openDialog('friends');
		}
		if (record) {
			this.battles = record.open;
			this.record = record;
			const mine = record.open.find((one) => one.state === 'Pending' && one.challenger === this.passport?.trainerName);
			const before = this.asked;
			this.asked = mine?.id;
			if (before && before !== mine?.id) void this.hearAnswer(before).catch(() => {});
		}
		if (trades) this.trades = trades;
		if (gifts) this.gifts = gifts;
		if (blocked) this.blocked = blocked;
		const call = this.calls.find((one) => !known.has(one.id));
		const question = this.asking().find((one) => !known.has(one.trainerName));
		const offer = this.offers.find((one) => !known.has(one.id));
		const done = trades?.closed.find((one) => one.state === 'Accepted' && one.proposer === this.passport?.trainerName && sent.has(one.id));
		if (call) this.tell({ words: `${call.challenger} wants to fight with you`, to: 'friends', isOld: () => !this.calls.some((one) => one.id === call.id) });
		if (question) this.tell({ words: `${question.trainerName} wants to know you`, to: 'friends', isOld: () => !this.asking().some((one) => one.trainerName === question.trainerName) });
		if (offer) this.tell({ words: `${offer.proposer} wants to trade with you`, to: 'trades', deal: { id: offer.id }, isOld: () => !this.offers.some((one) => one.id === offer.id) });
		if (done) this.tell({ words: `${done.recipient} said yes. ${called(this, done.requested)} is in your box`, to: 'box' });
		this.tell({ words: this.giftNews(), to: 'box', isOld: () => !this.wrapped.length });
		this.enterFight();
	}

	/** Says how the question for a battle ended. */
	private async hearAnswer(id: string) {
		this.tell({ words: newsOf(await api<Battle>(`/battles/${id}`), this.passport?.trainerName ?? '') });
	}

	private tell(news: Popup) {
		if (news.words) this.popups = [...this.popups.filter((one) => one.words !== news.words && !one.isOld?.()), news];
	}

	private asking() {
		return this.friends.filter((one) => one.state === 'AskedYou');
	}

	/** Somebody waits for an answer. */
	get isAsked() {
		return this.calls.length + this.asking().length + this.offers.length + this.invites.length > 0;
	}

	/** A battle that runs has 60 seconds for a turn, so it opens by itself. A catch comes first. */
	private enterFight() {
		const active = this.battles.find((one) => one.state === 'Active' && one.id !== this.fought);
		if (!active || this.mode !== 'walk') return;
		this.trip++;
		this.hold();
		this.mode = 'battle';
		this.dialog = null;
		this.isDecided = false;
		this.fight = active.id;
	}

	/** The song of the battle ends with the battle, and not when the player leaves the room. */
	decide(hasWon: boolean) {
		this.isDecided = true;
		if (hasWon) this.drama = 'joy';
		this.sound(hasWon ? 'won' : 'lost');
	}

	endFight(line: string) {
		this.fought = this.fight;
		this.fight = undefined;
		this.trail(line);
		this.need('battles');
	}

	/** Words about the gifts that are new, one time. */
	private giftNews() {
		const fresh = this.wrapped.filter((one) => !this.told.has(one.id));
		for (const one of fresh) this.told.add(one.id);
		return fresh.length > 1 ? `${fresh.length} gifts are in your box` : fresh.length ? `${fresh[0].from} sent you a gift. It is in your box` : '';
	}

	/** Words about a new message or an invite, one time. The chat on the screen shows its own. */
	private wordNews(): Popup {
		const { friends = [], groups = [] } = this.chats ?? {};
		const open = this.dialog === 'chat' ? (this.deal.id ?? this.deal.who) : undefined;
		const news = [
			...groups.filter((one) => one.isInvite).map((one) => ({ id: one.id, words: `Your friends ask you into the group ${one.name}`, to: 'friends' as const, deal: {}, isOld: () => !this.invites.some(({ id }) => id === one.id) })),
			...friends.filter((one) => this.unread.has(one.trainerName) && one.trainerName !== open).map((one) => ({ id: one.lastMessageId, words: `${one.trainerName} wrote to you`, to: 'chat' as const, deal: { who: one.trainerName }, isOld: () => !this.unread.has(one.trainerName) })),
			...groups.filter((one) => this.unread.has(one.id) && one.id !== open).map((one) => ({ id: one.lastMessageId!, words: `There are new words in ${one.name}`, to: 'chat' as const, deal: { id: one.id }, isOld: () => !this.unread.has(one.id) }))
		].filter(({ id }) => !this.told.has(id));
		for (const { id } of news) this.told.add(id);
		return news.length > 1 ? { words: 'Your friends wrote to you', to: 'friends', isOld: () => news.every((one) => one.isOld()) } : (news[0] ?? { words: '' });
	}

	/** Also for a gift that the news knows before the box does: the ids grow with the time. */
	isWrapped(id: string) {
		return this.wrapped.some((one) => one.id === id) || (!this.opened.includes(id) && this.gifts.every((one) => id > one.id));
	}

	unwrap(id: string) {
		// Only the ones that the server still shows, so the list on the device stays short.
		this.opened = [...this.opened.filter((old) => this.gifts.some((one) => one.id === old)), id];
		this.save();
	}

	private learn() {
		for (const { speciesId, caughtAt } of this.pokedex!.entries) {
			this.seen.add(speciesId);
			if (caughtAt) this.caught.add(speciesId);
		}
	}

	/** Asks for the way. A second time does no harm, so a lost answer can be asked again. */
	async travel(region: Region) {
		// Nobody walks into something while the answer is on its way.
		this.hold();
		try {
			await api('/passport/travel', { region });
		} catch (error) {
			this.trail();
			throw error;
		}
		this.reading++;
		this.passport = { ...this.passport!, region, openRegions: [...new Set([...this.passport!.openRegions, region])] };
	}

	async arrive(region: Region, isNew: boolean) {
		this.dialog = null;
		this.say('');
		await this.wipe(true);
		this.enterLand(region, false);
		this.view.draw();
		// The other land and its cave are painted before the trip starts, so nothing stops the boat on its way.
		this.view.paint(this.land(region, true), this.time);
		if (!calm) {
			const by = pick(['boat', 'plane'] as const);
			this.sound(by);
			await new Promise<void>((done) => (this.voyage = { to: region, by, done }));
		}
		this.voyage = undefined;
		this.trail(isNew ? `${REGION_WORDS[region]}. Nobody here knows you yet` : 'Good to be back');
		this.need('me');
		await this.wipe(false);
	}

	/** Back to the first screen, without a player. */
	private leave(head: string, line: string) {
		this.drama = undefined;
		this.trip++;
		this.reading++;
		this.meeting++;
		this.friends = [];
		this.battles = [];
		this.record = undefined;
		this.trades = undefined;
		this.fight = undefined;
		this.hangUp?.();
		this.dialog = null;
		this.gifts = [];
		this.listening++;
		this.chats = undefined;
		this.blocked = [];
		this.told.clear();
		this.popups = [];
		this.passport = undefined;
		this.loaded = Promise.resolve(false);
		this.mode = 'start';
		this.onMap = false;
		this.view.omen = undefined;
		this.stage.map.hidden = true;
		this.stage.ball.hidden = true;
		this.stage.wild.style.visibility = 'hidden';
		this.paintScene('Meadow');
		this.say(head, line);
		this.show("Let's go");
	}

	private forget() {
		this.save();
		this.leave('Who are you again?', 'It was a long time, so please sign in once more');
	}

	/** Each failure ends here: say what happened, and give one button. */
	private fail(error: unknown, head: string, still: string, retry: () => void, second = '') {
		if (error instanceof ApiError && error.status === 401) return this.forget();
		this.lose(head, `${explain(error)}. ${still}`, retry, second);
	}

	private lose(head: string, line: string, retry: () => void, second = '') {
		this.mode = 'lost';
		this.retry = retry;
		this.say(head, line);
		this.show('Try again', second);
	}

	// ---------- Words and buttons ----------

	private say(head: string | null, line = '') {
		if (head !== null) this.head = head;
		this.line = line;
	}

	private show(go: string, second = '') {
		this.go = go;
		this.second = second;
	}

	press() {
		if (this.mode === 'start') void this.begin();
		else if (this.mode === 'lost') this.retry();
		else if (this.mode === 'meet') void this.toss();
	}

	pressSecond() {
		if (this.mode === 'meet') {
			this.trip++;
			return this.comeBack(this.foe!.isLegend ? 'The light is gone. Walk on, and maybe you see it again' : `${this.foe!.name} watches you go`);
		}
		this.stepBack();
	}

	/** Goes where the compass points. */
	follow() {
		const { omen } = this.view;
		if (this.mode !== 'walk') return;
		if (omen) this.walk.walkTo(...omen.lights[omen.i]);
		else this.walk.follow();
	}

	wayOut() {
		const { exit } = this.walk.land;
		if (this.mode === 'walk' && exit) this.walk.walkTo((exit[0] + 0.5) * TILE, (exit[1] + 0.5) * TILE);
	}

	// ---------- The map ----------

	private land(region: Region, dark: boolean) {
		const key = `${region} ${dark}`;
		if (!this.lands.has(key)) this.lands.set(key, dark ? makeCave(region) : makeLand(region));
		return this.lands.get(key)!;
	}

	private enterLand(region: Region, dark: boolean, tile?: [number, number]) {
		const walk = new Walk(this.land(region, dark), tile);
		walk.fill();
		this.view.show(walk, this.time);
		this.view.omen = undefined;
		this.inCave = dark;
		// The other side of the cave is painted in a quiet moment, so nobody waits for it at the door.
		const other = this.land(region, !dark);
		const paint = () => this.walk.land.region === region && this.view.paint(other, this.time);
		if (typeof requestIdleCallback === 'undefined') setTimeout(paint, 1500);
		else requestIdleCallback(paint, { timeout: 4000 });
		this.here = undefined;
	}

	/** On the map, free to walk. */
	private trail(line = 'Touch the place where you want to go, or the compass') {
		this.stage.ball.hidden = true;
		this.stage.wild.style.visibility = 'hidden';
		this.stage.map.hidden = false;
		this.view.target = undefined;
		this.view.bits.length = 0;
		this.finger = undefined;
		this.walk.stop();
		this.onMap = true;
		this.drama = undefined;
		this.mode = 'walk';
		this.here = this.walk.tile.place;
		this.learn();
		this.sign();
		this.whisper(line);
		this.heard = undefined;
		this.needleIn = 0;
		this.show('');
		this.save();
		void this.sense();
		this.enterFight();
	}

	/** Words over the trainer. They stay as long as it takes to read them. */
	private whisper(line: string) {
		this.line = line;
		this.quietIn = 2 + line.length * 0.05;
	}

	private sign() {
		const { region } = this.walk.land;
		const all = [...this.species.values()].filter((one) => one.region === region && one.place === this.here);
		this.place = { name: PLACES[this.here!].name, count: `${all.filter((one) => this.caught.has(one.id)).length}/${all.length}` };
	}

	private turnNeedle() {
		const { walk, view } = this;
		const { omen } = view;
		const spot = omen ? undefined : walk.nearest();
		const [x, y] = omen ? omen.lights[omen.i] : spot ? [spot.x, spot.y] : [walk.me.x, walk.me.y];
		const [dx, dy] = [x - walk.me.x, y - walk.me.y];
		const some = !!(omen || spot);
		this.lights = !!omen;
		this.bearing = some ? Math.atan2(dy, dx) : undefined;
		this.toward = some ? compass(dx, dy) : '';
		this.close = !!spot && view.near(spot);
		if (!spot || !this.close || spot === this.heard || this.line) return;
		this.heard = spot;
		const times = this.stayed.place === this.here ? this.stayed.times : 0;
		const more = times > 3 ? '. The rare ones got used to you' : times > 1 ? '. Stay here, the shy ones come closer' : '';
		this.whisper(`Something moves in ${PLACES[spot.place].hides}${more}`);
	}

	/** Over the head of the trainer, but always on the screen. */
	private placeBubble() {
		const { bubble } = this.stage;
		const [x, y] = this.view.onScreen(this.walk.me.x, this.walk.me.y - (this.view.target ? 47 : 32));
		const half = bubble.offsetWidth / 2 + 10;
		const at = Math.max(half, Math.min(innerWidth - half, x));
		bubble.style.transform = `translate(${Math.round(at)}px, ${Math.round(y)}px) translate(-50%, -100%)`;
		bubble.style.setProperty('--tail', `${Math.round(x - at)}px`);
	}

	private stepMap(dt: number) {
		const { walk, view } = this;
		view.step(dt);
		if (this.strolls) return walk.step(dt);
		if (this.mode !== 'walk') return;
		if (this.line && (this.quietIn -= dt) < 0) this.line = '';
		// The map moves under a finger that stays, so look again where it points.
		if (this.finger && (this.lookAgain -= dt) < 0) this.pointTo(this.finger);
		walk.running = this.running !== this.shift;
		const steps = Math.floor(walk.stride * 2);
		walk.step(dt);
		// Two steps on land, but one long pull in the water.
		if (Math.floor(walk.stride * 2) > steps && (!/shallow|deep/.test(walk.tile.kind) || steps % 2)) this.sound(stepOn(walk.tile.kind, walk.tile.place), true);
		if (walk.tile.kind === 'door') return void this.through();
		const { place } = walk.tile;
		if (place !== this.here) {
			this.here = place;
			this.sign();
			const { news } = PLACES[place];
			if (news && !view.omen) this.whisper(news);
		}
		if ((this.needleIn -= dt) < 0) {
			this.needleIn = 0.1;
			this.turnNeedle();
		}
		if (view.omen) return this.stepOmen();
		const spot = walk.touching();
		if (spot) void this.bump(spot);
	}

	/** Through the mouth of the cave and out again. */
	private async through() {
		const { region, dark } = this.walk.land;
		const running = this.walk.running;
		this.hold();
		// The trainer goes on walking while the picture closes, and is already on the way when it opens.
		const stroll = (far: number) => {
			const { me } = this.walk;
			this.walk.running = running;
			this.walk.path = [[me.x, me.y + far]];
			this.strolls = true;
		};
		this.say('');
		this.sound('door');
		stroll(dark ? 30 : -30);
		await this.wipe(true);
		this.enterLand(region, !dark, dark ? this.land(region, false).mouth : undefined);
		this.walk.me.y += dark ? -34 : 44;
		stroll(dark ? 34 : -44);
		this.view.draw();
		// The new map is on the screen before it opens, so the first frame of the opening does not wait for it.
		await new Promise(requestAnimationFrame);
		await this.wipe(false);
		while (this.walk.path.length && !calm) await sleep(30);
		this.strolls = false;
		this.trail(dark ? 'Fresh air again' : PLACES.Cave.news);
	}

	/** Nothing moves and no button is there, because the story goes on by itself. */
	private hold() {
		this.mode = 'still';
		this.finger = undefined;
		this.walk.stop();
		this.show('');
	}

	private pointTo(finger: { x: number; y: number }) {
		this.finger = finger;
		this.lookAgain = 0.15;
		this.walk.walkTo(...this.view.pointAt(finger.x, finger.y));
	}

	pointer(event: PointerEvent) {
		const at = { x: event.clientX, y: event.clientY };
		if (event.type === 'pointerdown') {
			if (!this.onMap) return this.scene.touch(at.x, at.y, true);
			if (this.mode !== 'walk') return;
			(event.currentTarget as HTMLElement).setPointerCapture(event.pointerId);
			this.pointTo(at);
		} else if (event.type === 'pointermove') {
			if (this.finger) this.finger = at;
			else if (!this.onMap) this.scene.touch(at.x, at.y, false);
		} else this.finger = undefined;
	}

	key(way: Way, down: boolean) {
		if (!down) this.walk.keys.delete(way);
		else if (this.mode === 'walk' && !this.dialog) this.walk.keys.add(way);
	}

	hurry(down: boolean) {
		this.shift = down;
	}

	stopWalking() {
		this.shift = false;
		this.finger = undefined;
		this.walk.stop();
	}

	// ---------- A legend: the sky changes, everything gets quiet, and lights show a way ----------

	private async sense() {
		const mine = this.trip;
		if (this.view.omen || this.inCave) return;
		// Nobody waits for this answer, and the next walk asks again.
		const near = await api<{ isNear: boolean }>('/encounters/legend').then((one) => one.isNear, () => false);
		if (!near) return;
		await sleep(2500);
		if (mine === this.trip && this.mode === 'walk' && !this.view.omen && !this.inCave) this.startOmen();
	}

	private startOmen() {
		const { walk, view } = this;
		const all = walk.reach();
		const far = all.line.filter((i) => {
			const { place, kind } = walk.land.tiles[i];
			const [x, y] = walk.middle(i);
			return place !== 'Sea' && place !== 'Shore' && kind !== 'door' && Math.hypot(x - walk.me.x, y - walk.me.y) > 16 * TILE;
		});
		if (!far.length) return;
		const way = walk.way(pick(far.slice(0, 500)), all);
		view.omen = { lights: [...way.filter((_, i) => i % 4 === 3).slice(0, -1), way.at(-1)!], i: 0, since: view.clock };
		this.needleIn = 0;
		this.whisper('The air changed. There are lights between the trees');
	}

	private stepOmen() {
		const { view, walk } = this;
		const omen = view.omen!;
		const [dx, dy] = [omen.lights[omen.i][0] - walk.me.x, omen.lights[omen.i][1] - walk.me.y];
		if (Math.hypot(dx, dy) < 14) {
			if (omen.i === omen.lights.length - 1) return void this.meetLegend();
			omen.i++;
			navigator.vibrate?.(12);
			this.sound('light');
			this.whisper(['It is this way', 'The lights go on', 'Not far now', 'Something is waiting'][Math.min(3, Math.floor((omen.i / omen.lights.length) * 4))]);
		}
	}

	private async meetLegend(again = false) {
		const mine = ++this.trip;
		this.hold();
		this.drama = 'omen';
		this.say('Do not move');
		try {
			const [found] = await Promise.all([look('Legend', { again, known: this.known }), sleep(calm ? 200 : 1100)]);
			this.wildWidth = await loadSprite(this.wild, found.speciesId, found.isShiny);
			if (mine !== this.trip) return;
			this.view.omen = undefined;
			await this.appear(this.foeOf(found), this.walk.tile.place);
		} catch (error) {
			if (mine !== this.trip) return;
			if (error instanceof ApiError && error.code === 'encounter.no_legend') {
				this.view.omen = undefined;
				return this.trail('The light is gone. Maybe another day');
			}
			this.fail(error, 'The light is weak', 'It is still waiting', () => void this.meetLegend(true));
		}
	}

	// ---------- A meeting ----------

	private foeOf(found: Encounter): Foe {
		const species = this.species.get(found.speciesId)!;
		return { ...found, name: species.name, isLegend: !species.place, isRare: isRare(species.captureRate) };
	}

	private async bump(spot: Spot, again = false) {
		const mine = ++this.trip;
		this.mode = 'bump';
		this.finger = undefined;
		this.walk.stop();
		this.view.target = spot;
		navigator.vibrate?.(25);
		this.sound('rustle');
		this.say('Wait', `Something is in ${PLACES[spot.place].hides}`);
		this.show('', 'Step back');
		const stories = WAITING.map(([after, text]) => setTimeout(() => this.say(null, text), after));
		try {
			const [found] = await Promise.all([look(spot.place, { again, known: this.known }), sleep(calm ? 200 : 700)]);
			this.wildWidth = await loadSprite(this.wild, found.speciesId, found.isShiny);
			if (mine !== this.trip) return;
			const foe = this.foeOf(found);
			this.stayed = foe.isRare ? { place: '', times: 0 } : { place: spot.place, times: this.stayed.place === spot.place ? this.stayed.times + 1 : 1 };
			const { walk } = this;
			walk.land.spots.splice(walk.land.spots.indexOf(spot), 1);
			setTimeout(() => this.walk === walk && walk.grow(spot.place), GROWS_AGAIN);
			await this.appear(foe, spot.place);
		} catch (error) {
			if (mine === this.trip) this.fail(error, 'Lost the sound', 'It is still in there', () => void this.bump(spot, true), 'Step back');
		} finally {
			stories.forEach(clearTimeout);
		}
	}

	/** The one from before a reload. It waited. */
	private async meetAgain(found: Encounter) {
		this.waiting = undefined;
		this.wildWidth = await loadSprite(this.wild, found.speciesId, found.isShiny);
		await this.appear(this.foeOf(found), this.walk.tile.place);
	}

	private stepBack() {
		this.trip++;
		const spot = this.view.target;
		if (spot) this.walk.stepBack(spot);
		this.trail(spot ? 'You stepped back. It is still in there' : undefined);
	}

	/** From the map to the Pokémon that stands there. */
	private async appear(foe: Foe, place: Place) {
		const { wild, map } = this.stage;
		const mine = this.trip;
		const fresh = !this.seen.has(foe.speciesId);
		this.foe = foe;
		this.inBox = foe.inBox ?? 0;
		this.known = foe.id;
		this.throws = 0;
		this.seen.add(foe.speciesId);
		this.hold();
		this.paintScene(place, foe.isLegend);
		this.fit();
		wild.style.visibility = 'hidden';
		for (const one of wild.getAnimations()) one.cancel();
		if (!map.hidden) {
			const arrived = this.camera(true);
			// The Pokémon comes up while the camera still moves, so it is one move and not two.
			await sleep(calm ? 0 : CAMERA * 0.55);
			void arrived.then(() => {
				if (this.onMap) return;
				map.hidden = true;
				for (const one of map.getAnimations()) one.cancel();
			});
		}
		if (mine !== this.trip) return;
		this.view.target = undefined;
		this.onMap = false;
		wild.style.visibility = 'visible';

		if (!foe.isLegend) this.drama = foe;
		if (foe.isLegend) {
			this.drama = 'omen';
			this.sound('rise');
			this.say('Something very old', 'It is looking at you');
			await move(wild, [
				{ transform: 'translateY(-70%) scale(1.25)', filter: 'brightness(0)', opacity: 0 },
				{ transform: 'translateY(-34%) scale(1.25)', filter: 'brightness(0)', opacity: 1, offset: 0.5 },
				{ transform: 'translateY(-26%) scale(1.25)', filter: 'brightness(0)' }
			], 2600);
			navigator.vibrate?.([30, 60, 90]);
			this.drama = foe;
			this.sound('legend');
			this.scene.burst(70, { y: this.scene.feet - 20, color: '#ffe39a' });
			this.scene.poke(3);
			void move(wild, [{ transform: 'translateY(-26%) scale(1.25)', filter: 'brightness(8)' }, { transform: 'none', filter: 'brightness(1)' }], 700);
			this.say(foe.name, foe.isShiny ? 'Level 50, and in colors that almost nobody ever saw' : 'Level 50. There is only one, and it chose to show itself');
		} else {
			this.scene.burst(26);
			this.scene.poke(2);
			void move(wild, [
				{ transform: 'translateY(34%) scale(.9, .8)', filter: 'brightness(0)', opacity: 0 },
				{ transform: 'translateY(10%) scale(.96, .96)', filter: 'brightness(0)', opacity: 1, offset: 0.35 },
				{ transform: 'translateY(-10%) scale(.99, 1.03)', filter: 'brightness(.6)', offset: 0.65 },
				{ transform: 'none', filter: 'brightness(1)' }
			], 760);
			if (foe.isRare) {
				navigator.vibrate?.([15, 40, 15]);
				this.sound('sparkle');
				this.scene.burst(26, { y: this.scene.feet - 10, color: '#ffe39a' });
			}
			const words = foe.isShiny ? 'Look at its colors. Only 1 in 256 has them' : foe.isRare ? 'You do not see this one every day' : fresh ? 'You have never seen one before' : 'You know this one';
			this.say(`A ${foe.isShiny ? 'shiny' : foe.isRare ? 'rare' : 'wild'} ${foe.name}`, `Level ${foe.level}. ${words}`);
		}
		if (foe.isShiny) void this.glitter(foe);
		this.save();
		this.ready();
	}

	/** Into the grass, or back out of it: the map comes closer and fades, and the scene behind it settles. */
	private async camera(isIn: boolean) {
		const { map, back, front } = this.stage;
		const { me } = this.walk;
		const { target } = this.view;
		const [x, y] = this.view.onScreen(target?.x ?? me.x, target?.y ?? me.y - 8);
		map.style.transformOrigin = `${x}px ${y}px`;
		const far = { transform: 'none', opacity: 1 };
		const path = [far, { transform: calm ? 'none' : 'scale(1.7)', opacity: 1, offset: 0.4 }, { transform: calm ? 'none' : 'scale(2.4)', opacity: 0 }];
		const how = { duration: calm ? 160 : isIn ? CAMERA : CAMERA * 0.7, easing: 'cubic-bezier(.45, 0, .2, 1)' };
		if (isIn && !calm) for (const layer of [back, front]) {
			layer.style.transformOrigin = `50% ${this.scene.feet * this.scene.cell}px`;
			layer.animate([{ transform: 'scale(1.18)' }, { transform: 'none' }], { duration: CAMERA * 1.3, easing: 'cubic-bezier(.16, 1, .3, 1)' });
		}
		// A sign-out in the middle cancels it. That is no error.
		await map.animate(isIn ? path : [path[2], far], { ...how, fill: isIn ? 'forwards' : 'none' }).finished.catch(() => {});
	}

	/** Back on the map after a meeting. The player can walk at once. */
	private comeBack(line: string) {
		const { wild } = this.stage;
		const wasThere = wild.style.visibility === 'visible';
		this.trail(line);
		this.view.draw();
		if (wasThere) wild.style.visibility = 'visible';
		void this.camera(false).then(() => {
			if (this.onMap) wild.style.visibility = 'hidden';
		});
	}

	private async glitter(foe: Foe) {
		for (let i = 0; i < 3 && this.foe === foe && !this.onMap; i++) {
			this.scene.glitter();
			await sleep(420);
		}
	}

	private ready() {
		const { ball } = this.stage;
		for (const one of ball.getAnimations()) one.cancel();
		ball.hidden = false;
		this.mode = 'meet';
		this.show('Throw', 'Leave it alone');
	}

	// ---------- A throw ----------

	async toss() {
		if (this.mode !== 'meet') return;
		const foe = this.foe!;
		const { ball, wild } = this.stage;
		this.mode = 'still';
		this.throws++;
		this.show('');
		// Caught here, so a failure that comes during the flight is not an unhandled one.
		const reply = this.answer(foe, () => throwBall(foe)).then((value) => ({ value }), (error: unknown) => ({ error }));

		const [from, size] = [ball.getBoundingClientRect(), wild.getBoundingClientRect()];
		const feet = this.scene.feet * this.scene.cell;
		const [up, down] = [feet - size.height * 0.5 - (from.top + from.height / 2), feet - from.height * 0.4 - (from.top + from.height / 2)];
		const arc = Array.from({ length: 13 }, (_, i) => {
			const t = i / 12;
			return { transform: `translate(${Math.sin(t * Math.PI) * 26}px, ${up * t - Math.sin(t * Math.PI) * 90}px) rotate(${t * 540}deg) scale(${1.5 - t * 0.5})` };
		});
		this.sound('throw');
		await move(ball, arc, 520, 'linear');
		navigator.vibrate?.(15);
		this.sound('shut');
		void move(wild, [{ filter: 'brightness(1)', transform: 'none' }, { filter: 'brightness(6)', transform: 'scale(.9)', offset: 0.4 }, { filter: 'brightness(6)', transform: 'translateY(-40%) scale(0)' }], 300, 'ease-in');
		await move(ball, [{ transform: `translateY(${up}px)` }, { transform: `translateY(${down}px)`, offset: 0.6 }, { transform: `translateY(${down - 14}px)`, offset: 0.8 }, { transform: `translateY(${down}px)` }], 480, 'ease-in');

		// The ball shakes until the server knows. A slow answer is only a longer fight.
		this.say('Come on');
		let result: Awaited<typeof reply> | undefined;
		void reply.then((one) => (result = one));
		for (let shake = 1; ; shake++) {
			const side = shake % 2 ? 1 : -1;
			navigator.vibrate?.(8);
			this.sound('wobble');
			this.scene.poke(0.7);
			await move(ball, [0, 20, -14, 6, 0].map((d) => ({ transform: `translate(${side * d * 0.3}px, ${down}px) rotate(${side * d}deg)` })), 480);
			await sleep(260);
			if (result && shake >= ('value' in result && result.value.outcome === 'Caught' ? 3 : 1 + (this.throws % 2))) break;
			if (shake === 4) this.say('It is fighting', 'Hold on');
			if (shake === 9) this.say('What a fight', 'Your connection is slow. The ball is holding');
		}
		if ('value' in result) await this.finish(foe, result.value);
		else this.noAnswer(foe, result.error);
	}

	/** Asks again for a while when the connection drops, because the ball is still shaking. */
	private async answer(foe: Foe, ask: () => Promise<Throw>): Promise<Throw> {
		for (let tries = 0; ; tries++) {
			try {
				return await ask();
			} catch (error) {
				if (tries === 3 || !(error instanceof ApiError && error.status === 0)) throw error;
				await sleep(2000);
				ask = () => settle(foe);
			}
		}
	}

	private noAnswer(foe: Foe, error: unknown) {
		this.fail(error, 'Nobody knows yet', 'The ball is still closed', async () => {
			this.hold();
			this.say('Come on', 'Asking what happened');
			try {
				await this.finish(foe, await settle(foe));
			} catch (next) {
				this.noAnswer(foe, next);
			}
		});
	}

	private async finish(foe: Foe, { outcome, pokemonId }: Throw) {
		const { ball, wild } = this.stage;
		if (outcome === 'Caught') return this.got(foe, pokemonId!);
		ball.hidden = true;
		for (const one of wild.getAnimations()) one.cancel();
		this.scene.burst(18, { y: this.scene.feet - 8, color: '#ffffff' });
		this.scene.poke(1.6);
		this.sound(outcome === 'Fled' || outcome === 'Gone' ? 'fled' : 'free');
		if (outcome === 'Fled' || outcome === 'Gone') {
			this.drama = undefined;
			this.say(outcome === 'Fled' ? `${foe.name} ran away` : `${foe.name} walked away`, outcome === 'Fled' ? 'It was faster than you this time' : 'It got tired of waiting');
			await move(wild, [{ transform: 'none' }, { transform: 'translate(-12%, -20%)', offset: 0.2 }, { transform: 'translate(140vw, 0)' }], 700, 'ease-in');
			wild.style.visibility = 'hidden';
			await sleep(700);
			for (const one of wild.getAnimations()) one.cancel();
			return this.comeBack(foe.isLegend ? 'The light is gone. Walk on, and maybe you see it again' : `${foe.name} is out there somewhere`);
		}
		void move(wild, [{ transform: 'scale(0)', filter: 'brightness(6)' }, { transform: 'scale(1.08)', filter: 'brightness(1)', offset: 0.7 }, { transform: 'none', filter: 'none' }], 320);
		if (outcome === 'Lost') this.say(`${foe.name} is still here`, 'Your connection dropped, so that throw did not count. Throw again');
		else this.say(pick(['So close', 'It broke free', 'Almost']), `${foe.name} is still looking at you`);
		this.ready();
	}

	private async got(foe: Foe, pokemonId: string) {
		navigator.vibrate?.([20, 40, 60]);
		this.drama = 'joy';
		this.sound('caught');
		this.hold();
		this.say('Got it');
		this.scene.burst(50, { y: this.scene.feet - 4 });
		const fresh = !this.caught.has(foe.speciesId);
		this.caught.add(foe.speciesId);
		const balls = this.throws === 1 ? 'with the first ball' : `after ${this.throws} balls`;
		const story = `${foe.isLegend ? 'A legend, and it chose you. ' : ''}Level ${foe.level}, ${balls}. ${fresh ? `Number ${this.caught.size} in your Pokédex` : 'You know this one from before'}`;
		const { trainerName, trainerId } = this.passport!;
		const { speciesId, name, level, isShiny, isLegend, isRare } = foe;
		// The catch counts without a code too. The card asks for it again when the player saves the picture.
		const [code] = await Promise.all([this.codeOf(pokemonId).catch(() => undefined), sleep(calm ? 200 : 750)]);
		const { type1, type2, place } = this.species.get(speciesId)!;
		this.prize = { pokemonId, speciesId, name, level, isShiny, isLegend, isRare, type1, type2, place, trainerName, trainerId, look: lookOf(this.passport), caughtAt: new Date(), story, code };
		this.dialog = 'card';
	}

	private codeOf(pokemonId: string) {
		return post<{ code: string }>(`/pokemon/${pokemonId}/card`).then((one) => one.code);
	}

	/** The code on the picture. It throws when the connection drops. */
	async needCode() {
		if (this.prize && !this.prize.code) this.prize = { ...this.prize, code: await this.codeOf(this.prize.pokemonId) };
		return this.prize!;
	}

	/** The card of one from the box, the same as on the day when it was caught. */
	async cardOf(pokemonId: string): Promise<Prize> {
		const card = await api<Card>(`/cards/${await this.codeOf(pokemonId)}`);
		const isMine = card.trainerId === this.passport!.trainerId;
		return { ...printOf(card), pokemonId, look: isMine ? lookOf(this.passport) : undefined, story: `Caught by ${isMine ? 'you' : card.caughtBy}. Anybody can check its code` };
	}

	closeCard() {
		if (this.dialog !== 'card') return;
		this.dialog = null;
		this.comeBack(`${this.prize!.name} is walking with you now`);
	}

	// ---------- The picture ----------

	private paintScene(place: Place, aura = false) {
		this.time = timeNow();
		const { ink, sky } = this.scene.show(place, this.time, aura);
		this.ink = ink;
		document.documentElement.style.setProperty('--sky', sky[1]);
	}

	/** One moment of the world. */
	step(dt: number) {
		if (this.fight) return;
		if (this.onMap) {
			this.stepMap(dt);
			this.view.draw();
			this.placeBubble();
		} else if (!calm) {
			this.scene.step(dt);
			this.scene.draw();
		}
	}

	resize() {
		this.scene.resize(innerWidth, innerHeight);
		this.view.resize(innerWidth, innerHeight);
		this.view.draw();
		this.fit();
	}

	private fit() {
		const { wild } = this.stage;
		wild.style.top = `${this.scene.feet * this.scene.cell}px`;
		if (this.wildWidth) wild.style.width = `${this.wildWidth * this.scene.cell}px`;
	}

	private async wipe(shut: boolean, duration = 440) {
		const what = this.stage.world;
		const [x, y] = this.view.onScreen(this.walk.me.x, this.walk.me.y - 8);
		const [big, none] = [`circle(150% at ${x}px ${y}px)`, `circle(0 at ${x}px ${y}px)`];
		await what.animate({ clipPath: shut ? [big, none] : [none, big] }, { duration: calm ? 1 : duration, easing: shut ? 'cubic-bezier(.7, 0, .84, 0)' : 'cubic-bezier(.16, 1, .3, 1)', fill: shut ? 'forwards' : 'none' }).finished;
		if (!shut) for (const one of what.getAnimations()) one.cancel();
	}

	// ---------- What stays on the device ----------

	private get storageKey() {
		return `pokemon-in-home:${this.passport!.trainerId}`;
	}

	private kept(): Kept | undefined {
		try {
			return JSON.parse(localStorage.getItem(this.storageKey) ?? 'null') ?? undefined;
		} catch {
			return undefined;
		}
	}

	save() {
		if (!this.passport || !this.species.size) return;
		const { land, me } = this.walk;
		const kept: Kept = { region: land.region, dark: land.dark, tile: [Math.floor(me.x / TILE), Math.floor(me.y / TILE)], known: this.mode === 'meet' || this.mode === 'still' ? undefined : this.known, opened: this.opened, read: this.read };
		try {
			localStorage.setItem(this.storageKey, JSON.stringify(kept));
		} catch {
			/* A private window can refuse. Then the walk starts at home. */
		}
	}
}
