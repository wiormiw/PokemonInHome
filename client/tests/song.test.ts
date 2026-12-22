import { describe, expect, it } from 'vitest';
import { drumsAt, fadesOf, notesOf, pitch, type Song, SONGS, tuneOf } from '#lib/game/song.ts';

it('knows the number of a note', () => expect([pitch('a4'), pitch('c4'), pitch('f#5')]).toEqual([69, 60, 78]));

describe.each(Object.entries<Song>(SONGS))('%s', (_, song) => {
	it('has a melody of eight eighths for each chord', () => {
		expect(song.lead.length).toBe(song.chords.length);
		for (const bar of song.lead) expect(notesOf(bar).reduce((sum, one) => sum + one.long, 0), bar).toBe(8);
	});

	it('starts each bar on a note of its chord, or a soft neighbor', () => {
		const wrong = song.lead.filter((bar, i) => {
			const names = song.chords[i].split(' ').map((name) => pitch(name) % 12);
			const first = notesOf(bar)[0].pitch! % 12;
			// The seventh and the ninth above the lowest note still sound right.
			return !names.includes(first) && ![2, 10, 11].includes((first - names[0] + 12) % 12);
		});
		expect(wrong).toEqual([]);
	});
});

describe('what plays now', () => {
	const calm = { isInCave: false, isInBattle: false, isBumping: false, isOmen: false, isCaught: false };
	const foe = { isLegend: false, isRare: false, isShiny: false };

	it('follows the place', () => {
		expect(['Town', 'Forest', 'Sea', 'Meadow', 'Shore', 'Mountain', undefined].map((place) => tuneOf({ ...calm, place }))).toEqual(['town', 'forest', 'sea', 'road', 'road', 'road', 'road']);
		expect(tuneOf({ ...calm, isInCave: true, place: 'Cave' })).toBe('cave');
	});

	it('gets stronger with the Pokémon, also in a cave', () => {
		const play = (more: Partial<typeof foe>) => tuneOf({ ...calm, isInCave: true, foe: { ...foe, ...more } });
		expect([play({}), play({ isRare: true }), play({ isRare: true, isShiny: true }), play({ isLegend: true, isShiny: true })]).toEqual(['common', 'rare', 'shiny', 'legend']);
		expect(tuneOf({ ...calm, isInBattle: true, place: 'Town' })).toBe('rare');
	});

	it('holds its breath before a meeting', () => {
		expect(tuneOf({ ...calm, isBumping: true, place: 'Forest' })).toBe('hush');
		expect(tuneOf({ ...calm, isOmen: true, place: 'Forest' })).toBe('omen');
		expect(tuneOf({ ...calm, isCaught: true, place: 'Forest' })).toBe('joy');
		expect(tuneOf({ ...calm, isOmen: true, foe: { ...foe, isLegend: true } })).toBe('legend');
	});

	it('goes slowly from place to place and back, and fast into a meeting', () => {
		// The first one ends before the second one starts.
		for (const [from, to] of [['road', 'sea'], ['cave', 'road'], ['road', 'omen']] as const) expect(fadesOf(from, to), `${from} to ${to}`).toEqual({ out: 2, wait: 2, come: 1.8 });
		for (const from of ['joy', 'hush', 'common', 'legend'] as const) expect(fadesOf(from, 'forest'), from).toEqual({ out: 1, wait: 0.8, come: 1.2 });
		for (const [from, to] of [['road', 'hush'], ['hush', 'common'], ['omen', 'legend'], ['town', 'rare']] as const) expect(fadesOf(from, to).wait, `${from} to ${to}`).toBeLessThan(1);
	});

	it('builds a meeting up, bar after bar', () => {
		expect([0, 1, 2, 3, 4, 9].map((bar) => drumsAt(SONGS.legend, bar))).toEqual([1, 1, 2, 2, 3, 3]);
		expect([0, 4].map((bar) => drumsAt(SONGS.common, bar))).toEqual([1, 2]);
		expect([0, 4].map((bar) => drumsAt(SONGS.road, bar))).toEqual([2, 2]);
	});
});
