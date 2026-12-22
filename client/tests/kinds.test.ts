import { expect, it } from 'vitest';
import { finishOf } from '#lib/game/kinds.ts';

const card = (level: number, marks: Partial<Record<'isShiny' | 'isLegend' | 'isRare', boolean>> = {}) => finishOf({ level, isShiny: false, isLegend: false, isRare: false, ...marks });

it('gives more stars for a higher level', () => {
	expect([2, 19, 20, 34, 35, 50].map((level) => card(level).stars)).toEqual([1, 1, 2, 2, 3, 3]);
});

it('mixes rarity, shiny and level into one finish', () => {
	expect(card(5)).toMatchObject({ name: 'Common', foil: 'none', full: false });
	expect(card(25)).toMatchObject({ name: 'Uncommon', foil: 'glitter' });
	expect(card(40)).toMatchObject({ name: 'Star common', foil: 'glitter' });
	expect(card(5, { isRare: true })).toMatchObject({ name: 'Holo rare', foil: 'silver', full: false });
	expect(card(40, { isRare: true })).toMatchObject({ name: 'Ultra rare', foil: 'silver', full: true });
	expect(card(50, { isLegend: true, isRare: true })).toMatchObject({ name: 'Gold legend', foil: 'gold', full: true });
	expect(card(5, { isShiny: true })).toMatchObject({ name: 'Shiny holo', foil: 'rainbow', full: false });
	expect(card(40, { isShiny: true })).toMatchObject({ name: 'Shiny ultra', foil: 'rainbow', full: true });
	expect(card(50, { isShiny: true, isLegend: true })).toMatchObject({ name: 'Secret rare', foil: 'rainbow', full: true });
});
