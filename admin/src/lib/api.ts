import type { TrainerLook } from '../../../client/src/lib/api.ts';

export type Permission = 'HandleReports' | 'SuspendPlayers' | 'DeletePlayers' | 'ManageStaff';
export type Role = 'Moderator' | 'Admin';
export type Me = { email: string; role: Role; permissions: Permission[] };
export type Overview = { players: number; newThisWeek: number; online: number; openReports: number };
/** Without a look the game draws one from the number. */
export type Trainer = { trainerId: number; trainerName: string; look?: TrainerLook };
export type Report = Trainer & { messageId: string; playerId: string; hasLeft: boolean; text?: string; nickname?: string; at: string; reporters: string[]; suspendedUntil?: string };
/** The email is only there for an admin. */
export type Player = Trainer & { id: string; region: string; since: string; isOnline: boolean; email?: string; suspendedUntil?: string; suspensionReason?: string };
export type Member = { id: string; email: string; role: Role };

/** A refusal of the server, or status 0 when no answer came. */
export class ApiError extends Error {
	constructor(
		readonly status: number,
		message: string
	) {
		super(message);
	}
}

export async function api<T = void>(path: string, body?: unknown, method = body === undefined ? 'GET' : 'POST'): Promise<T> {
	let response: Response, text: string;
	try {
		response = await fetch(`/api${path}`, {
			method,
			headers: body === undefined ? {} : { 'Content-Type': 'application/json' },
			body: body === undefined ? undefined : JSON.stringify(body),
			signal: AbortSignal.timeout(20_000)
		});
		text = await response.text();
	} catch {
		throw new ApiError(0, 'The server does not answer. Check your connection');
	}
	if (response.ok) return (text ? JSON.parse(text) : undefined) as T;
	// A proxy in front can answer with something that is not JSON.
	let problem: { detail?: string; title?: string; errors?: Record<string, string[]> } = {};
	try {
		problem = JSON.parse(text);
	} catch {
		/* The status says enough. */
	}
	const words = response.status === 429 ? 'Too many tries. Wait a minute' : response.status >= 500 ? 'The server has a problem' : (Object.values(problem.errors ?? {})[0]?.[0] ?? problem.detail ?? problem.title ?? `The server refused this (${response.status})`);
	throw new ApiError(response.status, words.replace(/\.$/, ''));
}

const DAY = new Intl.DateTimeFormat('en', { dateStyle: 'medium' });
const MINUTE = new Intl.DateTimeFormat('en', { dateStyle: 'medium', timeStyle: 'short' });
const CLOCK = new Intl.DateTimeFormat('en', { timeStyle: 'short' });
export const day = (at: string) => DAY.format(new Date(at));
export const minute = (at: string) => (new Date(at).toDateString() === new Date().toDateString() ? `Today, ${CLOCK.format(new Date(at))}` : MINUTE.format(new Date(at)));
/** As the passport shows it. */
export const idOf = ({ trainerId }: Trainer) => `${trainerId}`.padStart(8, '0').replace(/^\d{4}/, '$& ');
/** The server writes "for ever" as the last day that it knows. */
export const until = (at: string) => (at.startsWith('9999') ? 'for ever' : `until ${minute(at).replace('Today', 'today')}`);
