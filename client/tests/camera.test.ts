import { describe, expect, it } from 'vitest';
import { CLEAR, cornerOf } from '#lib/game/camera.ts';

const land = { width: 1536, height: 1024 };
const screens = [{ width: 390, height: 844, zoom: 2.5 }, { width: 1440, height: 860, zoom: 3 }, { width: 360, height: 600, zoom: 2.5 }];

describe.each(screens)('on a screen of $width x $height', ({ width, height, zoom }) => {
	const view = { width: Math.ceil(width / zoom), height: Math.ceil(height / zoom) };
	const onScreen = (y: number) => (y - cornerOf({ x: 700, y }, land, view, zoom).y) * zoom;

	it('never puts the trainer under the words or the buttons', () => {
		for (let y = 8; y < land.height; y += 8) {
			expect(onScreen(y)).toBeGreaterThanOrEqual(CLEAR.top - zoom);
			expect(onScreen(y)).toBeLessThanOrEqual(height - CLEAR.bottom + 2 * zoom);
		}
	});

	it('shows only the map while the trainer is far from its edge', () => {
		const { x, y } = cornerOf({ x: 8, y: 500 }, land, view, zoom);
		expect(x).toBe(0);
		expect(y).toBeGreaterThan(0);
		expect(y + view.height).toBeLessThan(land.height);
	});
});
