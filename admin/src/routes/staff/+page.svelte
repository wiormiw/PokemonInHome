<script lang="ts">
	import { api, type Member, type Role } from '#lib/api.ts';
	import { desk, Task } from '#lib/desk.svelte.ts';
	import Wait from '#lib/Wait.svelte';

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
<div class="both">
	{#if staff}
		<table>
			<thead><tr><th scope="col">Email</th><th scope="col">Role</th><th scope="col"><span hidden>Actions</span></th></tr></thead>
			<tbody>
				{#each staff as one (one.id)}
					<tr>
						<td><b>{one.email}</b></td>
						<td>{one.role}</td>
						<td><div class="row do">
							{#if one.email === desk.me?.email}<span class="soft you">You</span>
							{:else if sure === one.id}<button class="stop" disabled={task.busy} onclick={() => remove(one)}>Yes, remove</button><button onclick={() => (sure = undefined)}>Cancel</button>
							{:else}<button class="stop plain" onclick={() => (sure = one.id)}>Remove</button>{/if}
						</div></td>
					</tr>
				{/each}
			</tbody>
		</table>
	{:else}<div>{#if !task.trouble}<Wait />{/if}</div>{/if}
	<form onsubmit={add}>
		<h2>Add somebody</h2>
		<label>Email<input type="email" bind:value={email} autocomplete="off" required maxlength="254" /><small>Not the email of a player account</small></label>
		<label>First password<input type="text" bind:value={password} autocomplete="off" required minlength="10" maxlength="128" /><small>10 characters or more. They change it under “You”</small></label>
		<label>Role<select bind:value={role}><option>Moderator</option><option>Admin</option></select><small>{role === 'Admin' ? 'Can do everything, also delete players and add staff' : 'Reports, and suspensions up to 7 days'}</small></label>
		<div><button class="main" disabled={task.busy}>Add</button></div>
	</form>
</div>

<style>
	.both { display: grid; grid-template-columns: minmax(0, 1fr) 360px; gap: 40px 64px; align-items: start; }
	.you { padding: 0 12px; line-height: 40px; }
	@media (max-width: 960px) { .both { grid-template-columns: minmax(0, 1fr); } form { max-width: 480px; } }
	@media (max-width: 1200px) { .you { line-height: inherit; } }
</style>
