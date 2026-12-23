import type { Card, Passport, TeamMember, TrainerLook } from '#lib/api.ts';
import { drawStar } from './figures.ts';
import { finishOf, longDate, spacedCode, spacedId } from './kinds.ts';
import type { Place } from './land.ts';
import { timeNow } from './light.ts';
import { dot, hash, type Ink, mix, stillPen } from './pixels.ts';
import { Scene } from './scene.ts';
import { loadSprite, sprite } from './sprites.ts';
import { drawFace, FACE, lookOf } from './trainer.ts';

export const CARD = { width: 1080, height: 1512 };
export const TRAINER_CARD = { width: 1080, height: 1200 };
/** What is printed on the card. Without a code nobody can check it, and only the own card knows the face. */
export type Print = {
	speciesId: number; name: string; level: number; isShiny: boolean; isLegend: boolean; isRare: boolean; type1: string; type2?: string; place?: Place;
	trainerName: string; trainerId: number; caughtAt: Date; look?: TrainerLook; code?: string;
};
/** From what the server knows about a code. */
export const printOf = (card: Card): Print => ({ ...card, name: card.speciesName, trainerName: card.caughtBy, caughtAt: new Date(card.caughtAt) });
export type Prize = Print & { pokemonId: string; story: string };

const TYPES: Record<string, string> = {
	Normal: '#b5b09a', Fire: '#f08a4b', Water: '#5c9ee8', Electric: '#f2c531', Grass: '#6fbf5a', Ice: '#83d3d6', Fighting: '#cf5a4e', Poison: '#a968b8', Ground: '#d3a960',
	Flying: '#94a9ee', Psychic: '#f27a9d', Bug: '#a3b833', Rock: '#b59f5c', Ghost: '#7d68a8', Dragon: '#7a63e0', Dark: '#76655a', Steel: '#9fb0be'
};
const RAINBOW = ['#f7b3b0', '#fbd7a0', '#f6efa6', '#b5e6ad', '#a5dcec', '#b9bdf2', '#e6b4ea'];
const [EDGE, UNIT] = [45, 9];
const PAPER = '#fbf8ec';
const INK = '#1f2b27';

/** The corners are cut in steps of one big pixel. */
const STEPS = [[0, 4], [1, 4], [1, 2], [2, 2], [2, 1], [4, 1], [4, 0]].map(([x, y]) => [x * UNIT, y * UNIT]);
const OUTLINE = [...STEPS, ...STEPS.toReversed().map(([x, y]) => [CARD.width - x, y]), ...STEPS.map(([x, y]) => [CARD.width - x, CARD.height - y]), ...STEPS.toReversed().map(([x, y]) => [x, CARD.height - y])];
export const CORNERS = `polygon(${OUTLINE.map(([x, y]) => `${(x / CARD.width) * 100}% ${(y / CARD.height) * 100}%`).join(',')})`;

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

/** The place where it was caught, painted for the card alone, so the card is the same on each screen. */
function placeOf(print: Print) {
	const scene = new Scene(document.createElement('canvas'), document.createElement('canvas'));
	scene.resize(480, 760);
	scene.show(print.place ?? 'Meadow', timeNow(print.caughtAt.getHours()), print.isLegend);
	return scene;
}

/** The part of a picture that is not empty. The files have a wide margin, and a small Pokémon would hang in the air. */
function trim(image: HTMLImageElement) {
	const { naturalWidth: w, naturalHeight: h } = image;
	const c = stillPen(Object.assign(document.createElement('canvas'), { width: w, height: h }));
	c.drawImage(image, 0, 0);
	const { data } = c.getImageData(0, 0, w, h);
	let [left, top, right, low] = [w, h, 0, 0];
	for (let y = 0; y < h; y++)
		for (let x = 0; x < w; x++) if (data[(y * w + x) * 4 + 3]) [left, top, right, low] = [Math.min(left, x), Math.min(top, y), Math.max(right, x + 1), y + 1];
	return low ? { x: left, y: top, w: right - left, h: low - top } : { x: 0, y: 0, w, h };
}

/** A trading card. The rarity, the colors and the level choose how it is printed. */
export async function drawCard(canvas: HTMLCanvasElement, print: Print) {
	const { width: wide, height: tall } = CARD;
	const { name: finish, foil, stars, full } = finishOf(print);
	const tone = TYPES[print.type1] ?? TYPES.Normal;
	const other = TYPES[print.type2 ?? print.type1] ?? tone;
	const wild = new Image();
	wild.crossOrigin = 'anonymous';
	await Promise.all([fonts(), loadSprite(wild, print.speciesId, print.isShiny, false, true)]);

	// Painted on a second sheet, so an old card stays until the new one is ready.
	const page = Object.assign(document.createElement('canvas'), CARD);
	const c = stillPen(page);
	c.imageSmoothingEnabled = false;
	c.beginPath();
	for (const [x, y] of OUTLINE) c.lineTo(x, y);
	c.clip();

	// The border: a pastel of the type for a common one, and foil for the others.
	const pastel = [mix(tone, '#ffffff', 0.5), mix(tone, '#ffffff', 0.38)];
	const metal = { none: pastel, glitter: pastel, silver: ['#f4f8fa', '#dbe5ea', '#b4c4cd', '#93a7b3', '#c6d3da'], gold: ['#fff3b0', '#ffdc5e', '#f0bb2c', '#c98f17', '#ffd23f'], rainbow: RAINBOW }[foil];
	for (let y = 0; y < tall / UNIT; y++)
		for (let x = 0; x < wide / UNIT; x++) {
			const shade = metal === pastel ? Math.floor(y / 3) % 2 : Math.floor((x + y * 0.6) / 5 + hash(x, y) * 0.5) % metal.length;
			dot(c, foil !== 'none' && hash(x + 3, y) > 0.965 ? '#ffffff' : metal[shade], x * UNIT, y * UNIT, UNIT, UNIT);
		}

	const w = wide - 2 * EDGE;
	const h = tall - 2 * EDGE;
	dot(c, INK, EDGE - UNIT, EDGE - UNIT, w + 2 * UNIT, h + 2 * UNIT);
	const paper = [mix(tone, PAPER, 0.62), mix(other, PAPER, 0.78)];
	for (let y = 0; y < h / UNIT; y++) for (let x = 0; x < w / UNIT; x++) dot(c, mix(paper[0], paper[1], Math.round(((y * UNIT) / h) * 8 + ((x + y) % 2) * 0.5) / 9), EDGE + x * UNIT, EDGE + y * UNIT, UNIT, UNIT);

	// The picture. The foil lies behind the Pokémon, the same as on a real card.
	const [left, right] = [81, wide - 81];
	const art = full ? { x: EDGE, y: EDGE, w, h } : { x: left, y: 162, w: right - left, h: 720 };
	if (!full) {
		dot(c, INK, art.x - 18, art.y - 18, art.w + 36, art.h + 36);
		dot(c, foil === 'none' || foil === 'glitter' ? '#f2e3a8' : metal[1], art.x - 9, art.y - 9, art.w + 18, art.h + 18);
	}
	const scene = placeOf(print);
	const k = art.w / 116;
	const [sx, sy, sh] = [(scene.W - 116) / 2, Math.min(scene.feet - (full ? 800 : 610) / k, scene.H - art.h / k), art.h / k];
	const lay = (one: HTMLCanvasElement) => c.drawImage(one, sx, sy, 116, sh, art.x, art.y, art.w, art.h);
	lay(scene.behind);
	if (foil !== 'none' && foil !== 'glitter') {
		c.save();
		c.globalCompositeOperation = 'overlay';
		for (let y = 0; y < art.h / UNIT; y++)
			for (let x = 0; x < art.w / UNIT; x++) {
				const at = Math.floor((x + y * 1.4) / 6) % metal.length;
				c.globalAlpha = hash(x, y + 7) > 0.96 ? 1 : 0.42;
				dot(c, c.globalAlpha === 1 ? '#ffffff' : metal[at], art.x + x * UNIT, art.y + y * UNIT, UNIT, UNIT);
			}
		c.restore();
		for (let i = 0; i < 16; i++) drawStar(c, art.x + 60 + hash(i, 1) * (art.w - 120), art.y + (full ? 150 : 50) + hash(i, 2) * 470, 2 + Math.floor(hash(i, 3) * 4), '#ffffff');
	}
	const body = trim(wild);
	const grow = Math.min(k * 1.12, (full ? 640 : 520) / body.h, (art.w - 60) / body.w);
	const [a, b] = [body.w * grow, body.h * grow];
	c.drawImage(wild, body.x, body.y, body.w, body.h, (wide - a) / 2, art.y + (scene.feet - sy + 4) * k - b, a, b);
	lay(scene.before);

	const word = writer(c);
	const soft = full ? '#d5e2d8' : '#4c5a54';
	const ink = full ? '#ffffff' : INK;
	if (full) {
		c.globalAlpha = 0.8;
		dot(c, '#0d1c18', EDGE, EDGE, w, 105);
		dot(c, '#0d1c18', EDGE, 900, w, tall - EDGE - 900);
		c.globalAlpha = 1;
		dot(c, metal[1], EDGE, 150, w, UNIT);
		dot(c, metal[1], EDGE, 891, w, UNIT);
	}
	word(print.name, left, 122, fit(c, print.name, 52, 640), ink);
	word(String(print.level), right, 122, `400 52px ${big}`, ink, 'right');
	word('Lv', right - String(print.level).length * 52 - 14, 122, `400 26px ${big}`, soft, 'right');

	// Types, and one star for each step of the level.
	let x = left;
	for (const type of [print.type1, print.type2]) {
		if (!type) continue;
		c.font = `600 40px ${small}`;
		const room = c.measureText(type).width + 48;
		dot(c, INK, x, 933, room, 66);
		dot(c, TYPES[type] ?? TYPES.Normal, x + 6, 939, room - 12, 54);
		dot(c, mix(TYPES[type] ?? TYPES.Normal, '#ffffff', 0.45), x + 6, 939, room - 12, 6);
		word(type, x + 24, 980, `600 40px ${small}`, INK);
		x += room + 15;
	}
	for (let i = 0; i < 3; i++) {
		drawStar(c, right - 30 - i * 72, 966, 6, INK);
		drawStar(c, right - 30 - i * 72, 966, 4, 3 - i <= stars ? '#ffd23f' : full ? '#46544e' : '#d9d5c4');
	}
	word(`No. ${String(print.speciesId).padStart(3, '0')}, caught ${longDate(print.caughtAt)}`, left, 1078, `400 40px ${small}`, soft);

	const rule = full ? '#51645b' : mix(tone, INK, 0.35);
	dot(c, rule, left, 1116, right - left, 5);
	let at = left;
	if (print.look) {
		const face = Object.assign(document.createElement('canvas'), { width: FACE, height: FACE });
		drawFace(stillPen(face), print.look);
		dot(c, INK, left, 1149, 144, 144);
		dot(c, '#a9d3dc', left + 9, 1158, 126, 126);
		c.drawImage(face, left + 9, 1158, 126, 126);
		at += 171;
	}
	word('Caught by', at, 1180, `400 34px ${small}`, soft);
	word(print.trainerName, at, 1234, `600 48px ${small}`, ink);
	word(`Trainer ${spacedId(print.trainerId)}`, at, 1284, `400 36px ${small}`, soft);
	if (print.code) {
		word('Code', right, 1180, `400 34px ${small}`, soft, 'right');
		word(spacedCode(print.code), right, 1240, `400 28px ${big}`, ink, 'right');
	}

	dot(c, rule, left, 1326, right - left, 5);
	// The oldest sign of a rare card: a circle, a diamond or a star.
	if (foil === 'none') dot(c, ink, left, 1379, 30, 30);
	else if (foil === 'glitter') for (let i = 0; i < 5; i++) dot(c, ink, left + 18 - (i < 3 ? i : 4 - i) * 6 - 3, 1379 + i * 6, (i < 3 ? i : 4 - i) * 12 + 6, 6);
	else {
		drawStar(c, left + 20, 1394, 5, INK);
		drawStar(c, left + 20, 1394, 4, metal[1]);
	}
	word(finish, left + 60, 1410, `400 32px ${big}`, ink);
	word('Pokémon in Home', right, 1407, `400 34px ${small}`, soft, 'right');

	const target = stillPen(canvas);
	target.clearRect(0, 0, wide, tall);
	target.drawImage(page, 0, 0);
}

const STAMPS: Record<string, string> = { Kanto: '#a33b2c', Johto: '#8f5414', Hoenn: '#1a6b60' };

/** A page of the passport with everything that the trainer did. */
export async function drawTrainerCard(canvas: HTMLCanvasElement, pass: Passport, since: string, stats: { name: string; value: string }[], team: TeamMember[]) {
	const c = stillPen(canvas);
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
	drawFace(stillPen(face), lookOf(pass));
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
