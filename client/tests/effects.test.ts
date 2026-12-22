import { expect, it } from 'vitest';
import { EFFECTS, stepOn } from '#lib/game/effects.ts';
import { TRIP } from '#lib/game/voyage.ts';

it('makes each step sound like its ground', () => {
	expect([stepOn('tuft', 'Meadow'), stepOn('road', 'Forest'), stepOn('floor', 'Town'), stepOn('floor', 'Cave'), stepOn('shallow', 'Shore'), stepOn('deep', 'Sea')]).toEqual(['grass', 'road', 'road', 'stone', 'splash', 'splash']);
});

it('is quiet again when a trip ends', () => {
	for (const by of ['boat', 'plane'] as const) expect(Math.max(...EFFECTS[by].map(({ at = 0, long }: { at?: number; long: number }) => at + long)), by).toBeLessThanOrEqual(TRIP);
});

it('has only sounds that a browser can play', () => {
	// A height or a loudness of 0 throws in an exponential change.
	for (const [name, blips] of Object.entries(EFFECTS)) for (const one of blips) expect(Math.min(one.from, ('to' in one && one.to) || 1, one.long, one.loud), name).toBeGreaterThan(0);
});
