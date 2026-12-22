import { expect, it } from 'vitest';
import { across } from '#lib/game/voyage.ts';

it('comes from the left, is in the middle half way, and never goes back', () => {
	expect([across(0), across(0.5), across(1)]).toEqual([-1, 0, 1]);
	const way = Array.from({ length: 41 }, (_, i) => across(i / 40));
	expect(way.every((x, i) => !i || x > way[i - 1])).toBe(true);
	expect(across(0.6) - across(0.4)).toBeLessThan(0.1);
});
