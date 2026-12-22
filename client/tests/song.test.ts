import { describe, expect, it } from 'vitest';
import { notesOf, pitch, type Song, SONGS, tuneOf } from '#lib/game/song.ts';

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
	const calm = { isInCave: false, isInBattle: false };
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
});
