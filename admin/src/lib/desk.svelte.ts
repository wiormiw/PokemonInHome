import { api, ApiError, type Me, type Permission } from './api.ts';

/** Who sits at the desk. Undefined: nobody signed in. Null: the server did not answer yet. */
class Desk {
	me = $state<Me | null>();
	/** Why the sign-in form is there. */
	line = $state('');

	may = (permission: Permission) => !!this.me?.permissions.includes(permission);

	async open() {
		this.me = null;
		this.line = '';
		try {
			this.me = await api<Me>('/admin/me');
		} catch (error) {
			this.me = undefined;
			if (!(error instanceof ApiError)) throw error;
			if (error.status === 403) {
				this.line = 'That is the account of a player. Staff have their own accounts';
				// Without it the cookie of the player stays here.
				await api('/auth/logout', undefined, 'POST').catch(() => {});
			} else if (error.status !== 401) this.line = error.message;
		}
	}

	/** The words for a refusal. A session that is over brings the sign-in form back. */
	explain(error: unknown) {
		if (!(error instanceof ApiError)) throw error;
		if (error.status === 401) {
			this.me = undefined;
			this.line = 'Your session is over. Sign in again';
		}
		return error.message;
	}
}
export const desk = new Desk();

/** One question at a time, with its answer in words. */
export class Task {
	busy = $state(false);
	trouble = $state('');

	async run(what: () => Promise<unknown>) {
		if (this.busy) return false;
		this.busy = true;
		this.trouble = '';
		try {
			await what();
			return true;
		} catch (error) {
			this.trouble = desk.explain(error);
			return false;
		} finally {
			this.busy = false;
		}
	}
}
