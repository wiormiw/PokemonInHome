import type { TrainerLook } from '#lib/api.ts';
import { drawStar } from './figures.ts';
import { longDate, type Rarity, rarityName, rarityOf, spacedCode, spacedId } from './kinds.ts';
import { dot, pen } from './pixels.ts';
import type { Scene } from './scene.ts';
import { drawFace, FACE } from './trainer.ts';

export const CARD = { width: 1080, height: 1350 };
/** What the picture shows. Without a code nobody can check it. */
export type Prize = {
	pokemonId: string; speciesId: number; name: string; level: number; isShiny: boolean; isLegend: boolean; isRare: boolean;
	trainerName: string; trainerId: number; caughtAt: Date; story: string; code?: string;
};

// The frame says at once what kind of catch it was.
const FRAMES: Record<Rarity, string[]> = {
	wild: ['#2c5a46', '#234a39'],
	rare: ['#b9cbd6', '#8fa9b8'],
	legend: ['#ffd23f', '#dc9f1c'],
	shiny: ['#f4a6a0', '#ffd98a', '#a9dd9c', '#8fd0e6', '#c3b2ea']
};
const [EDGE, VIEW, UNIT] = [45, 880, 9];

/** The Pokémon in the light in which it was caught. */
export async function drawCard(canvas: HTMLCanvasElement, prize: Prize, scene: Scene, wild: HTMLImageElement, look: TrainerLook) {
	const c = pen(canvas);
	const { width: wide, height: tall } = CARD;
	const rarity = rarityOf(prize);
	const inks = FRAMES[rarity];
	await Promise.allSettled([document.fonts.load('100px "Jersey 25"'), document.fonts.load('600 40px "Atkinson Hyperlegible Next Variable"')]);

	c.imageSmoothingEnabled = false;
	for (let y = 0; y < tall / UNIT; y++) for (let x = 0; x < wide / UNIT; x++) dot(c, inks[Math.floor((x + y) / 4) % inks.length], x * UNIT, y * UNIT, UNIT, UNIT);
	dot(c, '#10261f', EDGE - UNIT, EDGE - UNIT, wide - 2 * EDGE + 2 * UNIT, tall - 2 * EDGE + 2 * UNIT);

	const w = wide - 2 * EDGE;
	const side = Math.min(scene.W, 120);
	const k = w / side;
	const [x, y] = [(scene.W - side) / 2, Math.max(0, scene.feet - (VIEW / k) * 0.8)];
	const part = (one: HTMLCanvasElement) => c.drawImage(one, x, y, side, VIEW / k, EDGE, EDGE, w, VIEW);
	part(scene.behind);
	c.save();
	c.beginPath();
	c.rect(EDGE, EDGE, w, VIEW);
	c.clip();
	const [a, b] = [wild.naturalWidth * k, wild.naturalHeight * k];
	c.drawImage(wild, (wide - a) / 2, EDGE + (scene.feet - y) * k - b, a, b);
	c.restore();
	part(scene.before);

	const word = (text: string, x: number, y: number, font: string, ink: string, align: CanvasTextAlign = 'left') => {
		c.font = font;
		c.fillStyle = ink;
		c.textAlign = align;
		c.fillText(text, x, y);
	};
	const [big, small] = ['"Jersey 25", sans-serif', '"Atkinson Hyperlegible Next Variable", sans-serif'];
	const [left, right] = [84, wide - 84];
	word(prize.name, left, 1040, `400 124px ${big}`, '#eaf4e6');
	if (rarity !== 'wild') {
		word(rarityName(prize), right, 1034, `400 68px ${big}`, inks[0], 'right');
		for (const x of [EDGE - 4, wide - EDGE + 4])
			for (const y of [EDGE - 4, tall - EDGE + 4]) {
				drawStar(c, x, y, 11, '#10261f');
				drawStar(c, x, y, 7, rarity === 'rare' ? '#ffffff' : '#fff1a8');
			}
	}
	word(`Level ${prize.level}, caught ${longDate(prize.caughtAt)}`, left, 1100, `400 40px ${small}`, '#a9c4b2');
	dot(c, '#1a382d', left, 1136, right - left, 4);
	const face = Object.assign(document.createElement('canvas'), { width: FACE, height: FACE });
	drawFace(pen(face), look);
	c.drawImage(face, left, 1164, 108, 108);
	word(prize.trainerName, left + 132, 1210, `600 44px ${small}`, '#eaf4e6');
	word(`Trainer ${spacedId(prize.trainerId)}`, left + 132, 1262, `400 38px ${small}`, '#a9c4b2');
	if (!prize.code) return;
	word('Code', right, 1204, `400 38px ${small}`, '#a9c4b2', 'right');
	word(spacedCode(prize.code), right, 1264, `400 64px ${big}`, '#eaf4e6', 'right');
}
