import type { Place } from './land.ts';
import { mix } from './pixels.ts';

// The clock of the device decides, so no location permission is needed. A wrong clock changes only the colors.
export type Time = 'dawn' | 'day' | 'dusk' | 'night';
export type Palette = { sky: string[]; orb: string; far: string; near: string; tree: string; field: string; grass: string[]; ink: string };

const TIMES: Record<Time, Palette> = {
	dawn: { sky: ['#86aeca', '#a5bfca', '#cfcabb', '#f2cfa4', '#fbe5b8'], orb: '#fff3cf', far: '#8fa3a0', near: '#6b8a7c', tree: '#41685a', field: '#7fa765', grass: ['#6d9a58', '#578a4d', '#437843', '#326539', '#23502f', '#183d26'], ink: '#152638' },
	day: { sky: ['#5aa7dd', '#75b8e4', '#97cce9', '#bfe2ec', '#e2f3e4'], orb: '#fffbe0', far: '#86b7b5', near: '#5f9c86', tree: '#35735a', field: '#86bf5c', grass: ['#73b04f', '#5b9f47', '#448a40', '#317539', '#215c30', '#164627'], ink: '#0f2a40' },
	dusk: { sky: ['#23395b', '#4a5073', '#8f5561', '#e08a5c', '#f7c27a'], orb: '#ffe3a1', far: '#6d5668', near: '#4a4659', tree: '#2d3848', field: '#5f6b47', grass: ['#526142', '#43573d', '#344b37', '#274031', '#1c332a', '#122620'], ink: '#fff3de' },
	night: { sky: ['#0b1526', '#10213a', '#173150', '#20456a', '#2f6280'], orb: '#f3f1d6', far: '#1d4259', near: '#173547', tree: '#0f2735', field: '#1f4a45', grass: ['#1d4540', '#193e38', '#153630', '#112e29', '#0d2521', '#091c19'], ink: '#eaf4f0' }
};
const SHADE: Record<Time, [string, number]> = { dawn: ['#f2b27a', 0.16], day: ['#ffffff', 0], dusk: ['#2f2440', 0.45], night: ['#08182c', 0.64] };

/** The ground of each place when a Pokémon stands in front of you. "tall" is the height of the grass. */
export const GROUND: Record<Place, { tall: number; field?: string; grass?: string[] }> = {
	Meadow: { tall: 1 },
	Forest: { tall: 0.9, field: '#5c9a4c', grass: ['#4f8a45', '#3f7a40', '#336a3a', '#285a34', '#1d4a2d', '#143a24'] },
	Shore: { tall: 0.9, field: '#74c4da', grass: ['#66b9d4', '#58adcb', '#4a9fc0', '#3f91b4', '#3482a6', '#2f6b45'] },
	Sea: { tall: 0.9, field: '#3c86b8', grass: ['#3a82b2', '#3274a4', '#2a6594', '#235683', '#1c4770', '#163a5e'] },
	Mountain: { tall: 0.4, field: '#b8a47e', grass: ['#b09a74', '#9d8663', '#877255', '#6f5f48', '#594c3b', '#463c30'] },
	Cave: { tall: 0.22, field: '#4b4659', grass: ['#454053', '#3d394b', '#353142', '#2c2938', '#23212d', '#1a1922'] },
	Town: { tall: 0.38, field: '#8cc46a', grass: ['#7fb861', '#6da956', '#5b974c', '#4a8443', '#3a7039', '#2b5a2f'] }
};

export function timeNow(hour = new Date().getHours()): Time {
	if (hour < 5 || hour >= 19) return 'night';
	return hour < 8 ? 'dawn' : hour < 17 ? 'day' : 'dusk';
}

/** A color of the day in the light of this time. */
export const lit = (color: string, time: Time) => mix(color, ...SHADE[time]);

/** `aura` is the light that a legend brings with it, at any time of the day. */
export function palette(time: Time, place: Place, aura: boolean): Palette {
	const look = { ...TIMES[time] };
	const { field, grass } = GROUND[place];
	const paint = (color: string) => (place === 'Cave' ? color : lit(color, time));
	if (field && grass) Object.assign(look, { field: paint(field), grass: grass.map(paint) });
	if (place === 'Cave') Object.assign(look, { sky: ['#14131c', '#191823', '#1f1d2a', '#262433', '#2e2b3d'], ink: '#eaf4f0', orb: '#8fd6d0', far: '#262433', near: '#211f2c', tree: '#1b1924' });
	if (aura) Object.assign(look, { sky: ['#0a1c2a', '#10394a', '#2a7472', '#d3a047', '#fbe3a0'], ink: '#fff6d8', orb: '#fff3c0', far: '#1d4a55', near: '#173b45', tree: '#102b33' });
	return look;
}
