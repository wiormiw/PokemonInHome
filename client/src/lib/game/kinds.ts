// The same as EncounterRules.RareCaptureRate on the server.
const RARE = 45;

export type Rarity = 'wild' | 'rare' | 'legend' | 'shiny';
type Marks = { isShiny: boolean; isLegend: boolean; isRare: boolean };

export const isRare = (captureRate: number) => captureRate <= RARE;
export const rarityOf = (one: Marks): Rarity => (one.isShiny ? 'shiny' : one.isLegend ? 'legend' : one.isRare ? 'rare' : 'wild');
export const rarityName = (one: Marks) => (one.isShiny && one.isLegend ? 'Shiny legend' : { wild: '', rare: 'Rare', legend: 'Legend', shiny: 'Shiny' }[rarityOf(one)]);

export const spacedId = (id: number) => String(id).replace(/(....)(....)/, '$1 $2');
export const spacedCode = (code: string) => `${code.slice(0, 5)} ${code.slice(5)}`;
export const longDate = (date: string | Date) => new Date(date).toLocaleDateString('en-GB', { day: 'numeric', month: 'long', year: 'numeric' });
