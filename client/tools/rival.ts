// A second trainer for playing alone, only for a game on this computer: `pnpm rival [your trainer name]`.
// It stays online, says yes to each friend, trade and challenge, fights, offers one trade back, thanks for a gift with a gift, answers in a chat, comes into groups, and asks for one more battle when it lost.
import { HubConnectionBuilder, LogLevel } from '@microsoft/signalr';

const GAME = process.env.GAME ?? 'http://localhost:5080';
const NAME = 'Rival';
const HOME = { email: 'rival@example.com', password: 'only on this computer' };
// The password is in the open, so this account must never exist on a real server.
if (!['localhost', '127.0.0.1'].includes(new URL(GAME).hostname)) throw new Error('The rival plays only on this computer');

type Battle = { id: string; state: string; turn: number; winner?: string; challenger: Side; opponent: Side };
type Side = { trainer: string; ready: boolean; activeSlot: number; team: { slot: number; moves?: string[]; healsLeft?: number }[] };
type Friend = { trainerName: string; state: string; isOnline: boolean };

const sleep = (ms: number) => new Promise((done) => setTimeout(done, ms));
const log = (line: string) => console.log(new Date().toLocaleTimeString(), line);
let token = '';

async function call<T = unknown>(path: string, body?: unknown, method = 'POST'): Promise<{ ok: boolean; status: number; data: T }> {
	const response = await fetch(`${GAME}/api${path}`, {
		method,
		headers: { ...(token && { Authorization: `Bearer ${token}` }), ...(body !== undefined && { 'Content-Type': 'application/json' }) },
		body: body === undefined ? undefined : JSON.stringify(body)
	});
	if (response.status === 401 && token && path !== '/auth/login') {
		await signIn();
		return call(path, body, method);
	}
	const text = await response.text();
	return { ok: response.ok, status: response.status, data: (text ? JSON.parse(text) : undefined) as T };
}
const get = async <T>(path: string) => (await call<T>(path, undefined, 'GET')).data;

async function signIn() {
	token = '';
	const answer = await call<{ accessToken: string }>('/auth/login?bearer=true', HOME);
	if (!answer.ok) throw new Error(`The rival cannot sign in: ${answer.status}`);
	token = answer.data.accessToken;
}

const box = async () => (await get<{ items: { id: string }[] }>('/pokemon?pageSize=20')).items;

/** Catches like everybody else, until there is a team. */
async function fillTeam() {
	while ((await box()).length < 3) {
		const place = ['Meadow', 'Forest', 'Mountain'][Math.floor(Math.random() * 3)];
		const met = await call<{ id: string }>('/encounters', { place });
		if (met.ok) while ((await call<{ outcome: string }>(`/encounters/${met.data.id}/throws`)).data.outcome === 'Missed');
		await sleep(1000);
	}
}
const team = async () => {
	const all = (await box()).map((one) => one.id);
	return Array.from({ length: Math.min(3, all.length) }, () => all.splice(Math.floor(Math.random() * all.length), 1)[0]);
};

const over = new Set<string>();
let busy = false;
let again = false;
/** Looks at everything that is open. A message only says that there is something to see. */
async function look() {
	again = true;
	if (busy) return;
	busy = true;
	while (again) {
		again = false;
		try {
			for (const one of await get<Friend[]>('/friends'))
				if (one.state === 'AskedYou' && (await call('/friends', { trainerName: one.trainerName })).ok) log(`Friends with ${one.trainerName}`);
			for (const one of (await get<{ open: { id: string; proposer: string; recipient: string }[] }>('/trades')).open) if (one.recipient === NAME) await trade(one);
			const { open, finished } = await get<{ open: { id: string; state: string; opponent: string; challenger: string }[]; finished: { id: string }[] }>('/battles');
			for (const { id, state, opponent, challenger } of open) {
				if (state === 'Active') await fight(id);
				else if (opponent === NAME) {
					await sleep(1500);
					if ((await call(`/battles/${id}/accept`, { pokemonIds: await team() })).ok) log(`Said yes to ${challenger}`);
					again = true;
				}
			}
			for (const { id } of finished) if (!over.has(id)) void revenge(id);
			await talk();
		} catch (error) {
			log(`${error}`);
		}
	}
	busy = false;
}

/** Says yes, and then asks for one trade itself, so both sides can be tried. Its own offers do not come here. */
async function trade({ id, proposer }: { id: string; proposer: string }) {
	await sleep(1500);
	if (!(await call(`/trades/${id}/accept`)).ok) return;
	log(`Traded with ${proposer}`);
	const theirs = (await get<{ items: { id: string }[] }>(`/players/${encodeURIComponent(proposer)}/pokemon?pageSize=20`)).items;
	const [mine] = await team();
	const one = theirs[Math.floor(Math.random() * theirs.length)];
	if (one && (await call('/trades', { offeredPokemonId: mine, requestedPokemonId: one.id })).ok) log(`Offered ${proposer} a trade`);
}

const WORDS = ['I saw something in the tall grass today', 'My team is ready when you are', 'Did you find a shiny one yet?', 'The cave is dark. Take your lamp', 'Show me your favorite one'];
/** One answer for each chat where somebody else said the last word. */
async function talk() {
	const { friends, groups } = await get<{ friends: { trainerName: string }[]; groups: { id: string; name: string; isInvite: boolean; lastMessageId?: string }[] }>('/chats');
	for (const one of groups) if (one.isInvite && (await call(`/groups/${one.id}/join`)).ok) log(`Came into ${one.name}`);
	for (const path of [...friends.map((one) => `/friends/${encodeURIComponent(one.trainerName)}`), ...groups.filter((one) => one.lastMessageId).map((one) => `/groups/${one.id}`)]) {
		const [last] = (await get<{ items: { from: string }[] }>(`${path}/messages?pageSize=1`)).items;
		if (!last || last.from === NAME) continue;
		await sleep(1500);
		if ((await call(`${path}/messages`, { text: WORDS[Math.floor(Math.random() * WORDS.length)] })).ok) log(`Answered ${last.from}`);
	}
}

/** Everybody who gives something gets something else back. */
async function thank(got: string) {
	const [last] = await get<{ from: string }[]>('/gifts');
	const other = (await team()).find((id) => id !== got);
	await sleep(3000);
	if (last && other && (await call(`/pokemon/${other}/gift`, { trainerName: last.from })).ok) log(`Gave ${last.from} a gift back`);
}

async function fight(id: string) {
	const battle = await get<Battle>(`/battles/${id}`);
	const me = battle.challenger.trainer === NAME ? battle.challenger : battle.opponent;
	if (battle.state !== 'Active' || me.ready) return;
	const { moves = [], healsLeft } = me.team.find((one) => one.slot === me.activeSlot)!;
	const possible = moves.filter((one) => one !== 'Heal' || healsLeft);
	const luck = Math.random();
	await sleep(1000 + luck * 1500);
	await call(`/battles/${id}/actions`, { turn: battle.turn, action: luck < 0.6 ? 'Auto' : possible[Math.floor(Math.random() * possible.length)] });
}

/** It asks once after each battle that it lost and that the other one started, so it does not go on for ever. */
async function revenge(id: string) {
	over.add(id);
	const { winner, challenger } = await get<Battle>(`/battles/${id}`);
	log(winner ? `${winner} won` : 'A draw');
	if (!winner || winner === NAME || challenger.trainer === NAME) return;
	await sleep(15_000);
	if ((await call('/battles', { opponent: winner, pokemonIds: await team() })).ok) log(`Asked ${winner} for one more battle`);
}

await call('/auth/register', { ...HOME, trainerName: NAME, hometown: 'Johto' });
await signIn();
await fillTeam();
for (const { id } of (await get<{ finished: { id: string }[] }>('/battles')).finished) over.add(id);
const line = new HubConnectionBuilder().withUrl(`${GAME}/hubs/game`, { accessTokenFactory: () => token }).withAutomaticReconnect({ nextRetryDelayInMilliseconds: () => 3000 }).configureLogging(LogLevel.None).build();
for (const name of ['FriendsChanged', 'BattleChallenged', 'BattleChanged', 'TradeOffered', 'ChatChanged']) line.on(name, () => void look());
for (const name of ['PokedexChanged', 'FeedChanged', 'TradeCompleted', 'TradeClosed']) line.on(name, () => {});
line.on('GiftReceived', (id: string) => void thank(id).catch((error) => log(`${error}`)));
line.onreconnected(() => void look());
await line.start();
log('The rival is online');
const friend = process.argv[2];
if (friend) {
	const { ok, status, data } = await call<{ detail?: string }>('/friends', { trainerName: friend });
	log(ok ? `Asked ${friend} to be friends` : `${friend}: ${data?.detail ?? status}`);
}
void look();
// A message can get lost, and a token gets old.
setInterval(() => void look(), 20_000);
