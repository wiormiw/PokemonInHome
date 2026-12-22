/** What the game keeps of the server. `me` is the passport and the Pokédex. */
export type Part = 'me' | 'friends' | 'battles' | 'trades' | 'gifts' | 'blocks' | 'chats';

export const EVERYTHING: Part[] = ['me', 'friends', 'battles', 'trades', 'gifts', 'blocks', 'chats'];

/** What each live message makes old. The rest stays as it is, and nobody asks for it again. */
export const TOUCHES = {
	PokedexChanged: ['me'],
	GiftReceived: ['gifts'],
	FriendsChanged: ['friends'],
	BattleChallenged: ['battles'],
	BattleChanged: ['battles'],
	TradeOffered: ['trades'],
	TradeCompleted: ['trades'],
	TradeClosed: ['trades'],
	ChatChanged: ['chats']
} satisfies Record<string, Part[]>;

/** One thing in the game often sends two or three messages at once. They wait a moment for each other and become one question. */
export function gather(ask: (parts: Set<Part>) => void) {
	let parts: Set<Part> | undefined;
	return (...more: Part[]) => {
		if (!parts) {
			parts = new Set();
			setTimeout(() => {
				const all = parts!;
				parts = undefined;
				ask(all);
			}, 60);
		}
		for (const one of more) parts.add(one);
	};
}
