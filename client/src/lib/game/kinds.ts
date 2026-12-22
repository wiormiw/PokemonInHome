// The same as EncounterRules.RareCaptureRate on the server.
const RARE = 45;

type Marks = { isShiny: boolean; isLegend: boolean; isRare: boolean; level: number };
export type Foil = 'none' | 'glitter' | 'silver' | 'gold' | 'rainbow';
/** How a card is printed. On a full one the picture goes over the whole card. */
export type Finish = { name: string; foil: Foil; stars: 1 | 2 | 3; full: boolean };

export const isRare = (captureRate: number) => captureRate <= RARE;

/** Rarity, colors and level together. Wild ones have a level from 2 to 50. */
export function finishOf({ isShiny, isLegend, isRare, level }: Marks): Finish {
	const stars = level < 20 ? 1 : level < 35 ? 2 : 3;
	const full = stars === 3;
	if (isShiny) return { name: isLegend ? 'Secret rare' : full ? 'Shiny ultra' : 'Shiny holo', foil: 'rainbow', stars, full: full || isLegend };
	if (isLegend) return { name: 'Gold legend', foil: 'gold', stars, full: true };
	if (isRare) return { name: full ? 'Ultra rare' : 'Holo rare', foil: 'silver', stars, full };
	return { name: ['Common', 'Uncommon', 'Star common'][stars - 1], foil: stars > 1 ? 'glitter' : 'none', stars, full: false };
}

export const spacedId = (id: number) => String(id).replace(/(....)(....)/, '$1 $2');
export const spacedCode = (code: string) => `${code.slice(0, 5)} ${code.slice(5)}`;
export const longDate = (date: string | Date) => new Date(date).toLocaleDateString('en-GB', { day: 'numeric', month: 'long', year: 'numeric' });
