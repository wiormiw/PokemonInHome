import { expect, it } from 'vitest';
import { invite, Visitor } from '#lib/game/visitors.ts';

it('invites one that everybody knows, one that few people look for, and a rare one that flies', () => {
	for (let i = 0; i < 50; i++) {
		const guests = invite();
		expect(new Set(guests.map((one) => one.id)).size).toBe(3);
		expect(guests.map((one) => one.flies)).toEqual([false, false, true]);
	}
});

it('stays on the screen, rests and hops', () => {
	const guest = new Visitor(25, false, 0.5);
	let [air, ground] = [0, 0];
	for (let i = 0; i < 60 * 30; i++) {
		guest.step(1 / 30, 300);
		expect(guest.x).toBeGreaterThanOrEqual(0.06);
		expect(guest.x).toBeLessThanOrEqual(0.94);
		if (guest.up > 0) air++;
		else ground++;
	}
	expect(air).toBeGreaterThan(100);
	expect(ground).toBeGreaterThan(100);
});

it('jumps when somebody touches it', () => {
	const guest = new Visitor(25, false, 0.5);
	guest.jump();
	guest.step(0.2, 300);
	expect(guest.up).toBeGreaterThan(12);
});
