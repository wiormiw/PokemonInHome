import type { Place, Region } from '#lib/game/land.ts';

// The answers of the server, by hand from its contracts. A field without a value is not in the JSON.
/** Places in the lists of game/tailor.ts. Without one the trainer did not choose yet. */
export type TrainerLook = { body: number; skin: number; eyes: number; hair: number; hairColor: number; hat: number; shirt: number; shirtColor: number; pants: number; pantsColor: number; shoes: number };
export type Passport = { trainerId: number; trainerName: string; hometown: Region; region: Region; openRegions: Region[]; canOpenRegion: boolean; look?: TrainerLook };
/** Cover is the type of the attack against what beats this species. */
export type Types = { type1: string; type2?: string; cover: string };
/** A legend has no place. */
export type Species = { id: number; name: string; captureRate: number; region: Region; place?: Place } & Types;
export type Pokedex = { entries: { speciesId: number; caughtAt?: string; hasShiny: boolean }[] };
export type Encounter = { id: string; speciesId: number; level: number; expiresAt: string; isShiny: boolean; /** How many of the same kind I have. */ inBox?: number };
/** 10% more of one stat and 10% less of another, or neither. */
export type Nature = { name: string; more?: string; less?: string };
/** Moves are only there for my own, and only after I chose. */
export type Owned = { id: string; speciesId: number; level: number; caughtAt: string; isShiny: boolean; nickname?: string; originalTrainer: string; nature: Nature; moves?: Attack[] };
export type Card = {
	code: string; speciesId: number; speciesName: string; level: number; isShiny: boolean; isLegend: boolean; isRare: boolean; type1: string; type2?: string; place?: Place;
	caughtBy: string; trainerId: number; caughtAt: string; state: 'WithTrainer' | 'WithSomebodyElse' | 'Free';
};

export type Friend = { trainerName: string; trainerId: number; state: 'Friend' | 'Asked' | 'AskedYou'; isOnline: boolean; look?: TrainerLook };
/** A Pokémon that a friend gave to me. The id is of the gift. */
export type Gift = { id: string; from: string; speciesId: number; isShiny: boolean };
/** What a trade shows of a Pokémon. One from a box fits too. */
export type TradePokemon = Pick<Owned, 'id' | 'speciesId' | 'level' | 'isShiny' | 'nickname'>;
export type Trade = { id: string; proposer: string; recipient: string; state: 'Open' | 'Accepted' | 'Rejected' | 'Cancelled'; offered: TradePokemon; requested: TradePokemon };
/** Newest first. Closed has the last 20. */
export type Trades = { open: Trade[]; closed: Trade[] };
/** The Pokémon in a message comes from the server as it is now. */
export type Message = { id: string; from: string; text?: string; pokemon?: TradePokemon & { originalTrainer: string }; at: string };
/** `isLastMine`: I wrote it, maybe on another device, so it is not new. An invite has no messages before the yes. The first member can remove others. */
export type Group = { id: string; name: string; isInvite: boolean; members: string[]; invited: string[]; lastMessageId?: string; isLastMine: boolean };
/** Friends only has the ones with a message in the last 30 days. */
export type Chats = { friends: { trainerName: string; lastMessageId: string; isLastMine: boolean }[]; groups: Group[] };
/** What the trainer did. A trade gave `speciesId` for `otherSpeciesId`. */
export type FeedPost = {
	id: string; kind: 'Trade' | 'Gift' | 'BattleWon' | 'BattleDrawn' | 'LegendCaught' | 'ShinyCaught' | 'RegionOpened'; trainer: string; otherTrainer?: string;
	speciesId?: number; otherSpeciesId?: number; region?: Region; at: string; isShiny: boolean; isOtherShiny: boolean;
};
type BattleState = 'Pending' | 'Active' | 'Finished' | 'Declined' | 'Expired' | 'NoTeam';
export type BattleSummary = { id: string; state: BattleState; challenger: string; opponent: string };
export type TeamMember = { speciesId: number; isShiny: boolean; hasFainted: boolean };
export type FinishedBattle = { id: string; challenger: string; opponent: string; winner?: string; createdAt: string; challengerTeam: TeamMember[]; opponentTeam: TeamMember[] };
export type BattleRecord = { won: number; lost: number; drawn: number; open: BattleSummary[]; finished: FinishedBattle[]; lastTeam: string[] };
/** Caught counts each catch, also of the ones that live somewhere else now. */
export type TrainerRecord = { since: string; caught: number; shinies: number; legends: number; trades: number };
/** Moves and healsLeft are only there for my own. */
export type Fighter = { slot: number; pokemonId: string; speciesId: number; type1: string; type2?: string; hp: number; maxHp: number; isShiny: boolean; isSlowed: boolean; moves?: Attack[]; healsLeft?: number };
export type BattleSide = { trainer: string; ready: boolean; activeSlot: number; team: Fighter[] };
export type TurnEvent = { kind: 'Attack' | 'Faint' | 'Switch' | 'Heal' | 'Slowed'; byChallenger: boolean; slot: number; type?: string; damage?: number; effectiveness?: number; missed?: boolean; healed?: number };
/** Without a winner at the end it is a draw. */
export type Battle = { id: string; state: BattleState; turn: number; deadline: string; challenger: BattleSide; opponent: BattleSide; winner?: string; lastTurn: TurnEvent[] };
export type Attack = 'Quick' | 'Primary' | 'Secondary' | 'Heavy' | 'Cover' | 'Slow' | 'Heal';
export type BattleAction = Attack | 'SwitchTo1' | 'SwitchTo2' | 'SwitchTo3' | 'Auto';

/** Longer than the 10 seconds that the server gives itself, so a late answer is still heard. */
const PATIENCE = 20_000;

/** A refusal of the server, or status 0 when no answer came. */
export class ApiError extends Error {
	constructor(
		readonly status: number,
		readonly code: string,
		message: string,
		/** Field name to messages, from a form that the server did not accept. */
		readonly fields: Record<string, string[]> = {}
	) {
		super(message);
	}
}

export async function api<T = void>(path: string, body?: unknown, method = body === undefined ? 'GET' : 'POST'): Promise<T> {
	let response: Response, text: string;
	try {
		response = await fetch(`/api${path}`, {
			method,
			headers: body === undefined ? {} : { 'Content-Type': 'application/json' },
			body: body === undefined ? undefined : JSON.stringify(body),
			signal: AbortSignal.timeout(PATIENCE)
		});
		text = await response.text();
	} catch {
		throw new ApiError(0, 'offline', 'Your connection dropped');
	}
	if (response.ok) return (text ? JSON.parse(text) : undefined) as T;
	// A proxy in front can answer with something that is not JSON.
	let problem: { code?: string; detail?: string; title?: string; errors?: Record<string, string[]> } = {};
	try {
		problem = JSON.parse(text);
	} catch {
		/* The status says enough. */
	}
	throw new ApiError(response.status, problem.code ?? '', problem.detail ?? problem.title ?? 'The game did not understand that', problem.errors);
}

/** A POST without a body. */
export const post = <T = void>(path: string) => api<T>(path, undefined, 'POST');

export function explain(error: unknown): string {
	if (!(error instanceof ApiError)) throw error;
	if (error.status === 429) return 'That was a lot at once. Wait a minute';
	if (error.status >= 500) return 'The game has a problem on its side';
	// A refused form says more in its fields than in its message.
	return (Object.values(error.fields)[0]?.[0] ?? error.message).replace(/\.$/, '');
}
