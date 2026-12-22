<script lang="ts">
	import { api, type Member, type Role } from '#lib/api.ts';
	import { desk, Task } from '#lib/desk.svelte.ts';

	const task = new Task();
	let staff = $state.raw<Member[]>();
	let email = $state('');
	let password = $state('');
	let role = $state<Role>('Moderator');
	let sure = $state<string>();

	const load = () => task.run(async () => void (staff = await api<Member[]>('/admin/staff')));
	void load();

	async function add(event: SubmitEvent) {
		event.preventDefault();
		if (!(await task.run(() => api('/admin/staff', { email, password, role })))) return;
		email = password = '';
		await load();
	}
	const remove = async (one: Member) => {
		if (!(await task.run(() => api(`/admin/staff/${one.id}`, undefined, 'DELETE')))) return;
		sure = undefined;
		await load();
	};
</script>

<h1>Staff</h1>
<p class="trouble" aria-live="assertive">{task.trouble}</p>
{#if staff}
	<ul class="list">
		{#each staff as one (one.id)}
			<li class="one">
				<div><h2>{one.email}</h2><small>{one.role}</small></div>
				{#if one.email === desk.me?.email}<small>You</small>
				{:else if sure === one.id}<div class="row"><button class="stop" disabled={task.busy} onclick={() => remove(one)}>Yes, remove</button><button onclick={() => (sure = undefined)}>Cancel</button></div>
				{:else}<button class="stop" onclick={() => (sure = one.id)}>Remove</button>{/if}
			</li>
		{/each}
	</ul>
{/if}
<form onsubmit={add}>
	<h2>Add somebody</h2>
	<label>Email<input type="email" bind:value={email} autocomplete="off" required maxlength="254" /><small>Not the email of a player account</small></label>
	<label>First password<input type="text" bind:value={password} autocomplete="off" required minlength="10" maxlength="128" /><small>10 characters or more. They change it under "Your account"</small></label>
	<label>Role<select bind:value={role}><option value="Moderator">Moderator: reports, and suspensions up to 7 days</option><option value="Admin">Admin: everything</option></select></label>
	<div><button class="main" disabled={task.busy}>Add</button></div>
</form>

<style>
	.one { grid-template-columns: minmax(0, 1fr) auto; align-items: center; }
	form { max-width: 480px; }
</style>
