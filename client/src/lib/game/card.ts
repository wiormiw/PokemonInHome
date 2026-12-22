import type { Passport, TeamMember, TrainerLook } from '#lib/api.ts';
import { drawStar } from './figures.ts';
import { longDate, type Rarity, rarityName, rarityOf, spacedCode, spacedId } from './kinds.ts';
import { dot, type Ink, pen } from './pixels.ts';
import type { Scene } from './scene.ts';
import { sprite } from './sprites.ts';
import { drawFace, FACE, lookOf } from './trainer.ts';

export const CARD = { width: 1080, height: 1350 };
export const TRAINER_CARD = { width: 1080, height: 1200 };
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

const [big, small] = ['"Press Start 2P", monospace', 'DotGothic16, sans-serif'];
const fonts = () => Promise.allSettled([document.fonts.load('64px "Press Start 2P"'), document.fonts.load('40px DotGothic16')]);
const writer = (c: Ink) => (text: string, x: number, y: number, font: string, ink: string, align: CanvasTextAlign = 'left') => {
	c.font = font;
	c.fillStyle = ink;
	c.textAlign = align;
	c.fillText(text, x, y);
};

/** The biggest letters, up to this size, with which the text still fits. */
function fit(c: Ink, text: string, size: number, room: number) {
	do c.font = `400 ${size}px ${big}`;
	while (c.measureText(text).width > room && --size > 8);
	return c.font;
}

/** The Pokémon in the light in which it was caught. */
export async function drawCard(canvas: HTMLCanvasElement, prize: Prize, scene: Scene, wild: HTMLImageElement, look: TrainerLook) {
	const c = pen(canvas);
	const { width: wide, height: tall } = CARD;
	const rarity = rarityOf(prize);
	const inks = FRAMES[rarity];
	await fonts();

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

	const word = writer(c);
	const [left, right] = [84, wide - 84];
	word(prize.name, left, 1040, `400 64px ${big}`, '#eaf4e6');
	if (rarity !== 'wild') {
		word(rarityName(prize), right, 1034, `400 36px ${big}`, inks[0], 'right');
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
	word(spacedCode(prize.code), right, 1264, `400 30px ${big}`, '#eaf4e6', 'right');
}

const STAMPS: Record<string, string> = { Kanto: '#a33b2c', Johto: '#8f5414', Hoenn: '#1a6b60' };

/** A page of the passport with everything that the trainer did. */
export async function drawTrainerCard(canvas: HTMLCanvasElement, pass: Passport, since: string, stats: { name: string; value: string }[], team: TeamMember[]) {
	const c = pen(canvas);
	const { width: wide, height: tall } = TRAINER_CARD;
	const [ink, soft, line] = ['#3b2a1c', '#6f5740', '#cdb88f'];
	const [left, right] = [84, wide - 84];
	const pictures = team.map(({ speciesId, isShiny }) => Object.assign(new Image(), { crossOrigin: 'anonymous', src: sprite(speciesId, { shiny: isShiny }) }));
	const [, loaded] = await Promise.all([fonts(), Promise.allSettled(pictures.map((one) => one.decode()))]);

	c.imageSmoothingEnabled = false;
	for (let y = 0; y < tall / UNIT; y++) for (let x = 0; x < wide / UNIT; x++) dot(c, Math.floor((x + y) / 4) % 2 ? '#7d2f24' : '#97402f', x * UNIT, y * UNIT, UNIT, UNIT);
	dot(c, ink, EDGE - UNIT, EDGE - UNIT, wide - 2 * EDGE + 2 * UNIT, tall - 2 * EDGE + 2 * UNIT);
	dot(c, '#ecdfc0', EDGE, EDGE, wide - 2 * EDGE, tall - 2 * EDGE);
	const word = writer(c);

	const face = Object.assign(document.createElement('canvas'), { width: FACE, height: FACE });
	drawFace(pen(face), lookOf(pass));
	dot(c, ink, left, 90, 270, 270);
	dot(c, '#cdd9cf', left + 9, 99, 252, 252);
	c.drawImage(face, left + 9, 99, 252, 252);
	const at = left + 306;
	word(pass.trainerName, at, 172, fit(c, pass.trainerName, 64, right - at), ink);
	word(`Trainer ${spacedId(pass.trainerId)}`, at, 240, `600 42px ${small}`, ink);
	word(`From ${pass.hometown}, since ${longDate(since)}`, at, 292, `400 36px ${small}`, soft);
	pass.openRegions.forEach((region, i) => word(region, at + i * 150, 348, `400 26px ${big}`, STAMPS[region]));

	const half = (right - left - 48) / 2;
	stats.forEach(({ name, value }, i) => {
		const [x, y] = [left + (i % 2) * (half + 48), 400 + Math.floor(i / 2) * 116];
		dot(c, line, x, y, half, 4);
		word(name, x, y + 72, `400 36px ${small}`, soft);
		word(value, x + half, y + 74, fit(c, value, 28, half - c.measureText(name).width - 20), ink, 'right');
	});

	dot(c, line, left, 864, right - left, 4);
	word('Team', left, 1000, `400 34px ${big}`, ink);
	pictures.forEach((one, i) => {
		if (loaded[i].status === 'fulfilled') c.drawImage(one, left + 180 + i * 244, 876, 240, (240 * one.naturalHeight) / one.naturalWidth);
	});
}

/** On a phone the share sheet can save it too. */
export async function savePicture(canvas: HTMLCanvasElement, name: string) {
	const blob = await new Promise<Blob | null>((done) => canvas.toBlob(done));
	if (!blob) return;
	const file = new File([blob], `${name.toLowerCase()}.png`, { type: 'image/png' });
	if (navigator.canShare?.({ files: [file] }) && matchMedia('(pointer: coarse)').matches) return void navigator.share({ files: [file] }).catch(() => {});
	const link = Object.assign(document.createElement('a'), { href: URL.createObjectURL(blob), download: file.name });
	link.click();
	setTimeout(() => URL.revokeObjectURL(link.href), 1000);
}
