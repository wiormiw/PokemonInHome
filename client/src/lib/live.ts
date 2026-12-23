import type { HubConnection } from '@microsoft/signalr';

/** The messages with a screen. The names are in IGameClient on the server. */
type Heard = Record<'PokedexChanged' | 'GiftReceived' | 'FriendsChanged' | 'BattleChallenged' | 'BattleChanged' | 'TradeOffered' | 'TradeCompleted' | 'TradeClosed' | 'ChatChanged' | 'FeedChanged', (id: string) => void>;

/**
 * Listens to the server until the returned function is called. Nothing in the game waits for it: when it does not work,
 * the news comes with the next question. `back` is for what was said while the line was down.
 */
export function listen(heard: Heard, back: () => void) {
	let line: HubConnection | undefined;
	let over = false;
	let again: ReturnType<typeof setTimeout>;
	const wait = (tries: number) => Math.min(30_000, 1000 * 2 ** tries);

	async function start(tries = 0) {
		try {
			if (!line) {
				const { HubConnectionBuilder, LogLevel } = await import('@microsoft/signalr');
				line = new HubConnectionBuilder()
					.withUrl('/hubs/game')
					.withAutomaticReconnect({ nextRetryDelayInMilliseconds: ({ previousRetryCount }) => wait(previousRetryCount) })
					.configureLogging(LogLevel.None)
					.build();
				for (const [name, tell] of Object.entries(heard)) line.on(name, tell);
				line.onreconnected(back);
			}
			if (over) return;
			await line.start();
			if (over) await line.stop();
			else if (tries) back();
		} catch (error) {
			// Signed out. The next thing that the player does asks who they are.
			if (over || (error as { statusCode?: number }).statusCode === 401) return;
			again = setTimeout(start, wait(tries), tries + 1);
		}
	}
	void start();

	return () => {
		over = true;
		clearTimeout(again);
		void line?.stop();
	};
}
