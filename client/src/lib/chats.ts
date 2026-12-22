import { api, ApiError, type FeedPost, type Message } from './api.ts';

export const PAGE = 30;
type Words = { text?: string; pokemonId?: string };

/** One page of a chat, newest first. The path is the one of the friend or of the group. */
export const messagesOf = async (path: string, page = 1) => (await api<{ items: Message[] }>(`${path}/messages?page=${page}&pageSize=${PAGE}`)).items;

/** The first page over the ones that are here already. When it does not reach them, some are missing between, so it starts again. */
export function newest(here: Message[], page: Message[]) {
	const known = new Set(page.map((one) => one.id));
	return page.length === PAGE && here.some((one) => known.has(one.id)) ? [...page, ...here.filter((one) => !known.has(one.id))] : page;
}

/** Sends one message. After a lost answer it looks if the message is there, so nobody says the same thing two times. */
export async function say(path: string, me: string, words: Words, here: Message[]) {
	try {
		await api(`${path}/messages`, words);
	} catch (error) {
		if (!(error instanceof ApiError && error.status === 0)) throw error;
		const page = await messagesOf(path).catch(() => []);
		const arrived = page.some((one) => one.from === me && one.text === words.text && one.pokemon?.id === words.pokemonId && !here.some((old) => old.id === one.id));
		if (!arrived) throw error;
	}
}

/** The ids of the server grow with the time. */
export const isNewer = (last?: string, read?: string) => !!last && (!read || last > read);

/** One sentence for one piece of news. */
export function tell({ kind, trainer, otherTrainer, speciesId, otherSpeciesId, region, isShiny, isOtherShiny }: FeedPost, me: string, nameOf: (speciesId: number) => string) {
	const who = trainer === me ? 'You' : trainer;
	const other = otherTrainer === me ? 'you' : otherTrainer;
	const one = (id: number, shiny: boolean) => `${shiny ? 'a shiny ' : ''}${nameOf(id)}`;
	switch (kind) {
		case 'Trade': return `${who} traded ${one(speciesId!, isShiny)} for ${one(otherSpeciesId!, isOtherShiny)} with ${other}`;
		case 'Gift': return `${who} gave ${one(speciesId!, isShiny)} to ${other}`;
		case 'BattleWon': return `${who} won against ${other}`;
		case 'BattleDrawn': return `${who} and ${other} fought, and nobody won`;
		case 'LegendCaught': return isShiny ? `${who} caught ${one(speciesId!, true)}, a legend` : `${who} caught the legend ${nameOf(speciesId!)}`;
		case 'ShinyCaught': return `${who} caught ${one(speciesId!, true)}`;
		case 'RegionOpened': return `${who} came to ${region} for the first time`;
	}
}

const relative = new Intl.RelativeTimeFormat('en', { numeric: 'auto' });
export function ago(at: string, now = Date.now()) {
	const minutes = Math.floor((now - Date.parse(at)) / 60_000);
	if (minutes < 1) return 'just now';
	if (minutes < 60) return relative.format(-minutes, 'minute');
	return minutes < 24 * 60 ? relative.format(-Math.floor(minutes / 60), 'hour') : relative.format(-Math.floor(minutes / 60 / 24), 'day');
}
