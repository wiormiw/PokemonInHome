/** What the words at the top and the buttons at the bottom cover, in pixels of the screen. The trainer never stands there. */
export const CLEAR = { top: 210, bottom: 160 };

type Size = { width: number; height: number };

/** The point of the map in the corner of the screen. At the top and bottom edge it goes out of the map, so that the trainer stays in sight. */
export function cornerOf(me: { x: number; y: number }, land: Size, view: Size, zoom: number) {
	const x = Math.max(0, Math.min(land.width - view.width, me.x - view.width / 2));
	let y = Math.max(0, Math.min(land.height - view.height, me.y - view.height * 0.54));
	y = Math.min(y, me.y - CLEAR.top / zoom);
	y = Math.max(y, me.y - view.height + CLEAR.bottom / zoom);
	return { x: Math.round(x), y: Math.round(y) };
}
