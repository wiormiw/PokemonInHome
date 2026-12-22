import { readFileSync } from 'node:fs';
import { expect, test } from 'vitest';
import { type Facing, type Move, PARTS, sew, type Size, SIZES, STEPS } from '#lib/game/tailor.ts';
import { lookOf, type Part } from '#lib/game/trainer.ts';

const names = Object.keys(PARTS) as Part[];
const plain = { ...Object.fromEntries(names.map((part) => [part, 0])), hair: 1, eyes: 0 } as ReturnType<typeof lookOf>;

test('the server knows the same number of choices', () => {
	const code = readFileSync('../src/PokemonInHome.Domain/Players/TrainerLook.cs', 'utf8');
	const counts = [...code.matchAll(/const int \w+ = (\d+)/g)].map((one) => Number(one[1]));
	expect(names.map((part) => PARTS[part].length)).toEqual(counts);
});

test.each(names)('each choice of %s is a different picture', (part) => {
	const pictures = PARTS[part].map((_, i) => sew({ ...plain, [part]: i }, 'big', 'down', 'stand', 0).join());
	expect(new Set(pictures).size).toBe(PARTS[part].length);
});

test.each(['small', 'big'] as Size[])('nobody is cut off at the edge of the %s picture', (size) => {
	const { w, h } = SIZES[size];
	for (const [body] of PARTS.body.entries()) for (const [i] of PARTS.hair.entries())
		for (const [hat] of PARTS.hat.entries())
			for (const facing of ['up', 'down', 'left', 'right'] as Facing[]) for (const move of ['walk', 'run'] as Move[]) for (const step of [0, 4]) {
				const frame = sew({ ...plain, body, hair: i, hat, shirt: 5 }, size, facing, move, step);
				const edge = frame.some((color, at) => color && (at < w || at >= w * (h - 1) || at % w === 0 || at % w === w - 1));
				expect(edge, `body ${body}, hair ${i}, hat ${hat}, ${facing}, ${move} ${step}`).toBe(false);
			}
});

test.each(Object.keys(STEPS) as Move[])('%s has a different picture for the steps of one round', (move) => {
	for (const facing of ['up', 'down', 'right'] as Facing[]) {
		const pictures = Array.from({ length: STEPS[move] }, (_, step) => sew(plain, 'small', facing, move, step).join());
		expect(new Set(pictures).size, facing).toBeGreaterThanOrEqual(move === 'stand' ? 2 : 5);
	}
});

test.each(['swim', 'float'] as Move[])('the feet move in %s', (move) => {
	// Only the shoes differ between these two, so that is where the feet are.
	const feet = Array.from({ length: STEPS[move] }, (_, step) => {
		const [red, dark] = [0, 2].map((shoes) => sew({ ...plain, shoes }, 'small', 'right', move, step));
		return red.map((color, i) => +(color !== dark[i])).join();
	});
	expect(new Set(feet).size).toBeGreaterThanOrEqual(4);
});

test('a trainer without a look always gets the same one', () => {
	expect(lookOf({ trainerId: 12345678 })).toEqual(lookOf({ trainerId: 12345678 }));
	expect(lookOf({ trainerId: 1, look: plain })).toBe(plain);
});

test('about half of the trainers without a look are broad', () => {
	const broad = Array.from({ length: 1000 }, (_, i) => lookOf({ trainerId: 10_000_000 + i * 7919 })).filter((one) => one.body === 1).length;
	expect(broad).toBeGreaterThan(400);
	expect(broad).toBeLessThan(600);
});

test.each(['up', 'down', 'left', 'right'] as Facing[])('a lamp in the hand is seen from %s', (facing) => {
	const { w, h } = SIZES.small;
	for (const move of ['stand', 'walk', 'run'] as Move[]) {
		const [dark, lit] = [false, true].map((lamp) => sew(plain, 'small', facing, move, 0, lamp));
		expect(lit.filter((color, i) => color !== dark[i]).length).toBeGreaterThan(12);
		expect(lit.some((color, at) => color && (at % w === 0 || at % w === w - 1 || at >= w * (h - 1)))).toBe(false);
	}
});
