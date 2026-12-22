// All of these are written for this game. A note is its name, its octave and its length in eighths: g4:3. A rest is -:2.

/** Drums: 0 none, 1 soft, 2 a beat, 3 a drive. */
export type Song = { tempo: number; chords: string[]; lead: string[]; drums: 0 | 1 | 2 | 3; /** Fast small notes behind the melody. */ arp: 'fast' | 'slow'; /** Notes above it, like small stars. */ sparkles?: boolean; /** It starts from its first bar with little, and more comes in. */ builds?: boolean; /** A drum that rolls louder and louder. */ rolls?: boolean };
/** A song has parts, and each bar has one chord, from the lowest note to the highest. */
type Part = { chords: string[]; lead: string[] };
const song = (tempo: number, drums: Song['drums'], arp: Song['arp'], ...parts: Part[]): Song => ({ tempo, drums, arp, chords: parts.flatMap((one) => one.chords), lead: parts.flatMap((one) => one.lead) });

/** Meadow, shore and mountain: "Above the water". */
const road: Part = {
	chords: ['g2 b3 d4 g4', 'f#2 a3 d4 f#4', 'e2 g3 b3 e4', 'c3 g3 c4 e4', 'a2 g3 c4 e4', 'b2 f#3 b3 d4', 'c3 g3 c4 e4', 'd3 a3 d4 f#4'],
	lead: ['d5:3 b4:1 g4:2 b4:2', 'a4:3 d5:1 f#5:4', 'g5:3 f#5:1 e5:2 b4:2', 'c5:6 -:2', 'e5:3 d5:1 c5:2 a4:2', 'b4:3 d5:1 f#5:2 d5:2', 'e5:2 g5:2 c6:3 b5:1', 'a5:6 -:2']
};
const roadAgain: Part = { ...road, lead: [...road.lead.slice(0, 6), 'e5:2 c5:2 e5:2 g5:2', 'f#5:2 a5:2 d6:4'] };
const roadView: Part = {
	chords: ['e2 g3 b3 e4', 'b2 f#3 b3 d4', 'c3 g3 c4 e4', 'g2 b3 d4 g4', 'a2 e3 a3 c4', 'e2 g3 b3 e4', 'f2 a3 c4 f4', 'd3 a3 c4 f#4'],
	lead: ['b5:4 g5:2 e5:2', 'f#5:3 e5:1 d5:4', 'e5:2 g5:2 e5:2 c5:2', 'd5:6 -:2', 'c5:2 e5:2 a5:3 g5:1', 'g5:3 e5:1 b4:4', 'a4:2 c5:2 f5:2 a5:2', 'f#5:4 d5:2 -:2']
};

const town: Part = {
	chords: ['c3 g3 c4 e4', 'a2 e3 a3 c4', 'f2 c4 f4 a4', 'g2 b3 d4 g4', 'c3 g3 c4 e4', 'e2 b3 e4 g4', 'f2 a3 c4 f4', 'g2 b3 d4 f4'],
	lead: ['e5:2 g5:1 e5:1 c5:2 g4:2', 'a4:2 c5:1 e5:1 c5:4', 'a4:2 c5:1 f5:1 e5:2 c5:2', 'd5:6 -:2', 'e5:2 g5:1 e5:1 c5:2 g4:2', 'b4:2 e5:1 g5:1 e5:4', 'f5:2 e5:1 d5:1 c5:2 a4:2', 'b4:2 d5:2 g5:2 -:2']
};
const townEvening: Part = {
	chords: ['a2 e3 a3 c4', 'e2 b3 e4 g4', 'f2 a3 c4 f4', 'c3 g3 c4 e4', 'd3 a3 d4 f4', 'a2 e3 a3 c4', 'f2 a3 c4 f4', 'g2 b3 d4 g4'],
	lead: ['c5:3 d5:1 e5:4', 'g5:3 e5:1 b4:4', 'a4:2 c5:2 f5:3 a5:1', 'g5:6 -:2', 'f5:3 e5:1 d5:2 a4:2', 'c5:3 b4:1 a4:4', 'a4:2 c5:2 f5:2 a5:2', 'g5:4 d5:2 -:2']
};

const forest: Part = {
	chords: ['e2 b3 e4 g4', 'd3 a3 d4 f#4', 'c3 g3 c4 e4', 'b2 f#3 b3 d4', 'e2 b3 e4 g4', 'd3 a3 d4 f#4', 'a2 e3 a3 c4', 'b2 f#3 b3 d#4'],
	lead: ['b4:2 e5:1 f#5:1 g5:4', 'f#5:2 d5:2 a4:4', 'g4:2 c5:1 d5:1 e5:2 d5:2', 'b4:6 -:2', 'b4:2 e5:1 f#5:1 g5:2 b5:2', 'a5:2 f#5:2 d5:4', 'c5:2 e5:2 a5:2 g5:2', 'f#5:6 -:2']
};
const forestDeep: Part = {
	chords: ['c3 g3 c4 e4', 'd3 a3 d4 f#4', 'e2 b3 e4 g4', 'e2 b3 e4 g4', 'c3 g3 c4 e4', 'd3 a3 d4 f#4', 'b2 f#3 b3 d4', 'b2 f#3 b3 d#4'],
	lead: ['e5:3 d5:1 c5:4', 'f#5:3 e5:1 d5:4', 'g5:2 f#5:1 e5:1 b4:4', 'e5:2 g5:2 b5:2 -:2', 'c5:2 e5:2 g5:4', 'a5:2 f#5:2 d5:4', 'd5:2 b4:2 f#4:4', 'b4:2 d#5:2 f#5:2 -:2']
};

const sea: Part = {
	chords: ['d3 a3 d4 f#4', 'b2 f#3 b3 d4', 'g2 d3 g3 b3', 'a2 e3 a3 c#4', 'd3 a3 d4 f#4', 'f#2 c#4 f#4 a4', 'g2 d3 g3 b3', 'a2 e3 a3 c#4'],
	lead: ['a4:4 d5:2 e5:2', 'f#5:6 d5:2', 'b4:4 d5:2 g5:2', 'e5:6 -:2', 'f#5:4 a5:2 f#5:2', 'c#5:4 a4:4', 'b4:2 d5:2 g5:4', 'e5:6 -:2']
};
const seaFar: Part = {
	chords: ['g2 d3 g3 b3', 'd3 a3 d4 f#4', 'e2 b3 e4 g4', 'b2 f#3 b3 d4', 'g2 d3 g3 b3', 'd3 a3 d4 f#4', 'e2 b3 e4 g4', 'a2 e3 a3 c#4'],
	lead: ['g5:6 f#5:2', 'f#5:4 d5:4', 'e5:4 g5:2 b5:2', 'b5:4 a5:2 f#5:2', 'g5:4 d5:2 b4:2', 'a4:4 d5:4', 'e5:2 g5:2 b5:4', 'a5:6 -:2']
};

const cave: Part = {
	chords: ['a2 e3 a3 c4', 'a2 f3 a3 d4', 'g2 d3 g3 a#3', 'a2 e3 a3 c4', 'f2 c3 f3 a3', 'a2 e3 a3 c4', 'a#2 f3 a#3 d4', 'e2 b2 e3 g#3'],
	lead: ['a4:4 c5:2 b4:2', 'd5:4 a4:4', 'a#4:4 g4:2 -:2', 'e4:6 -:2', 'a4:4 c5:2 f5:2', 'e5:4 c5:4', 'd5:4 a#4:2 f4:2', 'e4:4 g#4:2 -:2']
};

const wild: Part = {
	chords: ['d3 a3 d4 f4', 'd3 a3 d4 f4', 'a#2 f3 a#3 d4', 'c3 g3 c4 e4', 'd3 a3 d4 f4', 'f2 c4 f4 a4', 'g2 d4 g4 a#4', 'a2 e4 a4 c#5'],
	lead: ['d5:1 d5:1 f5:1 d5:1 a5:2 f5:2', 'd5:1 e5:1 f5:1 g5:1 a5:4', 'a#5:2 a5:1 f5:1 d5:2 f5:2', 'g5:3 e5:1 c5:4', 'd5:1 d5:1 f5:1 d5:1 a5:2 d6:2', 'c6:2 a5:1 f5:1 c5:4', 'a#5:2 g5:1 d5:1 g5:2 a#5:2', 'a5:3 e5:1 c#5:2 -:2']
};
const wildHope: Part = {
	chords: ['a#2 f3 a#3 d4', 'c3 g3 c4 e4', 'a2 e3 a3 c4', 'd3 a3 d4 f4', 'a#2 f3 a#3 d4', 'c3 g3 c4 e4', 'a2 e4 a4 c#5', 'a2 e4 a4 c#5'],
	lead: ['d6:3 c6:1 a#5:4', 'c6:3 a#5:1 g5:4', 'a5:3 g5:1 e5:2 c5:2', 'f5:2 a5:2 d6:4', 'd6:2 a#5:2 f5:2 d5:2', 'e5:2 g5:2 c6:4', 'c#5:2 e5:2 a5:2 c#6:2', 'e6:6 -:2']
};

const legend: Part = {
	chords: ['c3 g3 c4 d#4', 'c3 g3 c4 d#4', 'g#2 d#3 g#3 c4', 'a#2 f3 a#3 d4', 'c3 g3 c4 d#4', 'c#3 g#3 c#4 f4', 'g#2 d#3 g#3 c4', 'g2 d4 g4 b4'],
	lead: ['c5:3 d#5:3 g5:2', 'c6:4 g5:2 d#5:2', 'g#5:3 g5:3 d#5:2', 'f5:3 d5:3 a#4:2', 'c5:3 d#5:3 g5:2', 'g#5:4 f5:2 c#5:2', 'd#5:2 g#5:2 c6:2 d#6:2', 'd6:3 b5:3 g5:2']
};
const legendRises: Part = {
	chords: ['g#2 d#3 g#3 c4', 'a#2 f3 a#3 d4', 'c3 g3 c4 d#4', 'd#3 a#3 d#4 g4', 'g#2 d#3 g#3 c4', 'a#2 f3 a#3 d4', 'g2 d4 g4 b4', 'g2 d4 g4 b4'],
	lead: ['c6:4 g#5:4', 'd6:4 a#5:4', 'd#6:3 d6:3 c6:2', 'g5:6 a#5:2', 'g#5:2 c6:2 d#6:4', 'f6:3 d6:3 a#5:2', 'b5:4 d6:2 g5:2', 'b5:2 d6:2 f6:2 -:2']
};

/** It is yours. */
const joy: Part = {
	chords: ['g2 b3 d4 g4', 'c3 g3 c4 e4', 'd3 a3 d4 f#4', 'g2 b3 d4 g4', 'e2 b3 e4 g4', 'c3 g3 c4 e4', 'd3 a3 d4 f#4', 'g2 b3 d4 g4'],
	lead: ['g5:1 g5:1 g5:1 d5:1 g5:2 b5:2', 'c6:3 b5:1 a5:2 g5:2', 'a5:1 a5:1 f#5:1 d5:1 a5:2 c6:2', 'b5:6 -:2', 'b5:2 g5:1 b5:1 e6:2 d6:2', 'c6:2 e5:1 g5:1 c6:4', 'a5:2 d5:1 f#5:1 a5:2 c6:2', 'g5:4 d5:2 -:2']
};

/** Something is in the grass: each note is a little higher than the one before. */
const hush: Part = {
	chords: ['d2 a2 d3 f3', 'd#2 a#2 d#3 f#3', 'e2 b2 e3 g3', 'a2 e3 a3 c#4'],
	lead: ['d4:1 -:1 d4:1 -:1 d4:1 d4:1 f4:1 f4:1', 'd#4:1 -:1 d#4:1 -:1 d#4:1 d#4:1 f#4:1 f#4:1', 'e4:1 e4:1 g4:1 e4:1 g4:1 g4:1 a#4:1 a#4:1', 'a4:1 a4:1 c#5:1 a4:1 c#5:1 e5:1 g5:1 a5:1']
};

export const SONGS = {
	road: song(126, 2, 'fast', road, roadAgain, roadView, roadAgain),
	town: song(104, 1, 'slow', town, townEvening),
	forest: song(108, 1, 'fast', forest, forestDeep),
	sea: song(88, 0, 'fast', sea, seaFar),
	cave: song(72, 0, 'slow', cave),
	/** The same meeting, with more behind it the rarer the Pokémon is. */
	common: { ...song(132, 2, 'slow', wild, wildHope), builds: true },
	rare: { ...song(146, 3, 'fast', wild, wildHope), builds: true },
	shiny: { ...song(146, 3, 'fast', wild, wildHope), builds: true, sparkles: true },
	legend: { ...song(160, 3, 'fast', legend, legendRises), builds: true },
	joy: { ...song(132, 2, 'fast', joy), builds: true, sparkles: true },
	hush: { ...song(140, 0, 'fast', hush), builds: true, rolls: true },
	/** The song of a legend from far away: the same notes at half the speed. */
	omen: { ...song(80, 0, 'slow', legend, legendRises), builds: true }
} satisfies Record<string, Song>;
export type Tune = keyof typeof SONGS;

/** What plays now. A place has a song, and a Pokémon in front of the player is more important than the place. */
export function tuneOf({ place, isInCave, isInBattle, isBumping, isOmen, isCaught, foe }: { place?: string; isInCave: boolean; isInBattle: boolean; isBumping: boolean; isOmen: boolean; isCaught: boolean; foe?: { isLegend: boolean; isRare: boolean; isShiny: boolean } }): Tune {
	if (isInBattle) return 'rare';
	if (isCaught) return 'joy';
	if (foe) return foe.isLegend ? 'legend' : foe.isShiny ? 'shiny' : foe.isRare ? 'rare' : 'common';
	if (isBumping) return 'hush';
	if (isOmen) return 'omen';
	if (isInCave) return 'cave';
	return place === 'Town' ? 'town' : place === 'Forest' ? 'forest' : place === 'Sea' ? 'sea' : 'road';
}

const MEETINGS: Tune[] = ['common', 'rare', 'shiny', 'legend'];
/** In seconds: how long the old song goes out, when the new one starts, and how long that one comes in. */
export function fadesOf(from: Tune | undefined, to: Tune): { out: number; wait: number; come: number } {
	// The short tune of the catch comes first.
	if (to === 'joy') return { out: 0.6, wait: 0.9, come: 0.4 };
	if (to === 'hush') return { out: 0.7, wait: 0.25, come: 0.5 };
	if (MEETINGS.includes(to)) return from === 'hush' || from === 'omen' ? { out: 0.5, wait: 0, come: 0.3 } : { out: 0.8, wait: 0.7, come: 0.5 };
	// The way back from a meeting is short, or the next one comes before the song of the place is there.
	if (from === 'hush' || from === 'joy' || MEETINGS.includes(from!)) return { out: 1, wait: 0.8, come: 1.2 };
	// Two songs in two keys at once sound wrong, so the first one ends before the second one starts.
	return from ? { out: 2, wait: 2, come: 1.8 } : { out: 0, wait: 0, come: 1.8 };
}

/** The drums of a bar, counted from the start of the song. */
export const drumsAt = ({ drums, builds }: Song, played: number) => (builds ? Math.min(drums, 1 + Math.floor(played / 2)) : drums) as Song['drums'];

const STEPS: Record<string, number> = { c: 0, d: 2, e: 4, f: 5, g: 7, a: 9, b: 11 };
/** The number of a note, where a4 is 69. */
export const pitch = (name: string) => STEPS[name[0]] + (name[1] === '#' ? 1 : 0) + 12 * (Number(name.at(-1)) + 1);
export const notesOf = (bar: string) =>
	bar.split(' ').map((one) => {
		const [name, long] = one.split(':');
		return { pitch: name === '-' ? undefined : pitch(name), long: Number(long) };
	});
