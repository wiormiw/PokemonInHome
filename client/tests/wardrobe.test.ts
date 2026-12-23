import { expect, test } from 'vitest';
import { PARTS } from '#lib/game/tailor.ts';
import { ROWS } from '#lib/game/wardrobe.ts';

test('the wardrobe has every part one time', () => {
	expect(ROWS.map((row) => row.part).sort()).toEqual(Object.keys(PARTS).sort());
});

test.each(ROWS)('every choice of $part has a name, and only the colors have a color', ({ part, names, colors }) => {
	expect(names.length).toBe(PARTS[part].length);
	expect(names.some((name) => name.startsWith('#'))).toBe(false);
	expect(colors ?? PARTS[part]).toEqual(PARTS[part]);
	expect(!!colors).toBe(PARTS[part][0].startsWith('#'));
});
