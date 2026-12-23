export type Ink = CanvasRenderingContext2D | OffscreenCanvasRenderingContext2D;

/** The player asked their device for less motion. The scene stands still, and the words carry the story. */
export const calm = typeof matchMedia !== 'undefined' && matchMedia('(prefers-reduced-motion: reduce)').matches;

export const sleep = (ms: number) => new Promise<void>((done) => setTimeout(done, ms));
export const pick = <T>(list: readonly T[]): T => list[Math.floor(Math.random() * list.length)];

/** The same number between 0 and 1 for the same input, so a map or a hill looks the same each time. */
export const hash = (a: number, b = 0) => {
	const s = Math.sin(a * 127.1 + b * 311.7) * 43758.5453;
	return s - Math.floor(s);
};

const rgb = (hex: string) => [1, 3, 5].map((i) => parseInt(hex.slice(i, i + 2), 16));
export const mix = (a: string, b: string, t: number) => {
	const [x, y] = [rgb(a), rgb(b)];
	return '#' + x.map((v, i) => Math.round(v + (y[i] - v) * t).toString(16).padStart(2, '0')).join('');
};

export const dot = (c: Ink, color: string, x: number, y: number, w = 1, h = 1) => {
	c.fillStyle = color;
	c.fillRect(x, y, w, h);
};
export const disc = (c: Ink, color: string, cx: number, cy: number, r: number, flat = 1) => {
	c.fillStyle = color;
	for (let y = -r; y <= r; y++) {
		const w = Math.round(Math.sqrt(r * r - y * y));
		c.fillRect(cx - w, cy + Math.round(y * flat), w * 2, 1);
	}
};

export const move = (el: HTMLElement, frames: Keyframe[], duration: number, easing = 'ease-out') =>
	el.animate(frames, { duration: calm ? 1 : duration, easing, fill: 'forwards' }).finished;

let still: CanvasRenderingContext2DSettings | undefined;
/** For the app, which only makes still pictures: every sheet in memory, because the graphics chip of a phone is slow with many small squares. */
export const drawInMemory = () => void (still = { willReadFrequently: true });
export const pen = (canvas: HTMLCanvasElement) => canvas.getContext('2d', still)!;
/** For a picture that is made once and then read. */
export const stillPen = (canvas: HTMLCanvasElement) => canvas.getContext('2d', { willReadFrequently: true })!;
export const sheet = (w: number, h: number) => new OffscreenCanvas(w, h).getContext('2d', still)!;
