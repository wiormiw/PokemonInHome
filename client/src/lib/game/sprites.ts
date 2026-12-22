import { calm, dot, pen } from './pixels.ts';

// The one place for the pictures. The server keeps them in its own storage.
const FROM = '/api/sprites/';

/** The rare colors have the same file names in another folder. */
export const sprite = (id: number, { shiny = false, moving = false, back = false } = {}) => {
	const alive = moving && !calm;
	return `${FROM}${alive ? 'animated/' : ''}${back ? 'back/' : ''}${shiny ? 'shiny/' : ''}${id}.${alive ? 'gif' : 'png'}`;
};

/** A dark shape for a picture that does not come. The game goes on without it. */
function shape() {
	const canvas = Object.assign(document.createElement('canvas'), { width: 40, height: 40 });
	for (let y = 0; y < 34; y++) {
		const w = Math.round(Math.sqrt(1 - ((y - 17) / 17) ** 2) * 16);
		dot(pen(canvas), '#1b2a2a', 20 - w, y + 6, w * 2, 1);
	}
	for (const x of [13, 23]) dot(pen(canvas), '#ffe98a', x, 18, 4, 4);
	return canvas.toDataURL();
}

/**
 * Shows a Pokémon and answers with the width of its picture. Firefox still tells the size of the old picture right after a new one,
 * so image.naturalWidth is wrong here: a small one after a big one was drawn as wide as the big one.
 */
export async function loadSprite(image: HTMLImageElement, id: number, shiny: boolean, back = false, still = false): Promise<number> {
	for (const src of [...(still ? [] : [sprite(id, { shiny, moving: true, back })]), sprite(id, { shiny, back }), shape()]) {
		const fresh = new Image();
		fresh.crossOrigin = image.crossOrigin;
		fresh.src = src;
		const late = new Promise<boolean>((done) => setTimeout(done, 8000, false));
		if (await Promise.race([fresh.decode().then(() => true, () => false), late])) {
			image.src = src;
			return fresh.naturalWidth;
		}
	}
	return 40;
}
