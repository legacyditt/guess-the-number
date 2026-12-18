<script lang="ts">
	/**
	 * Root page orchestrating player authentication, active game sessions, and leaderboard views.
	 */
	import { onMount } from 'svelte';
	import { api, ApiError } from '#lib/api/client.ts';
	import type { AuthResponse, GameState, LeaderboardEntry } from '#lib/types/api.ts';
	import AuthTerminal from '#lib/components/AuthTerminal.svelte';
	import GameArena from '#lib/components/GameArena.svelte';
	import LeaderboardTable from '#lib/components/LeaderboardTable.svelte';

	const SESSION_KEY = 'gtn_auth_session';

	let auth = $state<AuthResponse | null>(null);
	let game = $state<GameState | null>(null);
	let leaderboard = $state<LeaderboardEntry[]>([]);
	let view = $state<'auth' | 'arena' | 'leaderboard'>('auth');
	let loadingGame = $state(false);
	let loadingBoard = $state(false);
	let globalError = $state<string | null>(null);

	async function loadLeaderboard() {
		loadingBoard = true;
		try {
			leaderboard = await api.getLeaderboard(10);
		} catch {
			// Public leaderboard failure should not block login or active gameplay
		} finally {
			loadingBoard = false;
		}
	}

	async function startNewGame(token: string) {
		loadingGame = true;
		globalError = null;
		try {
			game = await api.startGame(token);
			view = 'arena';
		} catch (err) {
			if (err instanceof ApiError && err.status === 401) {
				handleLogout();
				return;
			}
			globalError = err instanceof ApiError ? err.message : 'Gagal memulai game baru.';
		} finally {
			loadingGame = false;
		}
	}

	async function handleAuthSuccess(session: AuthResponse) {
		auth = session;
		sessionStorage.setItem(SESSION_KEY, JSON.stringify(session));
		await Promise.all([startNewGame(session.token), loadLeaderboard()]);
	}

	function handleGameChange(updated: GameState) {
		game = updated;
		if (updated.status === 'won') {
			void loadLeaderboard();
		}
	}

	function handleLogout() {
		auth = null;
		game = null;
		sessionStorage.removeItem(SESSION_KEY);
		view = 'auth';
	}

	onMount(async () => {
		void loadLeaderboard();

		const saved = sessionStorage.getItem(SESSION_KEY);
		if (!saved) return;

		try {
			const parsed = JSON.parse(saved) as AuthResponse;
			if (parsed?.token && new Date(parsed.expiresAt).getTime() > Date.now()) {
				auth = parsed;
				await startNewGame(parsed.token);
			} else {
				sessionStorage.removeItem(SESSION_KEY);
			}
		} catch {
			sessionStorage.removeItem(SESSION_KEY);
		}
	});
</script>

<svelte:head>
	<title>Guess the Number</title>
</svelte:head>

{#if globalError}
	<div
		role="alert"
		class="border-b-2 border-[#EF4444] bg-[#450A0A] px-6 py-2.5 text-center text-xs font-bold text-[#FCA5A5]"
	>
		{globalError}
	</div>
{/if}

{#if view === 'leaderboard'}
	<LeaderboardTable
		entries={leaderboard}
		loading={loadingBoard}
		onBack={() => (view = auth && game ? 'arena' : 'auth')}
		onRefresh={loadLeaderboard}
	/>
{:else if view === 'arena' && auth && game}
	<GameArena
		username={auth.username}
		token={auth.token}
		{game}
		topPlayers={leaderboard}
		onGameChange={handleGameChange}
		onNewGame={() => auth && startNewGame(auth.token)}
		onOpenLeaderboard={() => {
			void loadLeaderboard();
			view = 'leaderboard';
		}}
		onLogout={handleLogout}
	/>
{:else}
	<AuthTerminal topPlayers={leaderboard} onSuccess={handleAuthSuccess} />
{/if}

{#if loadingGame}
	<div class="fixed inset-0 z-50 flex items-center justify-center bg-[#111110]/60 p-4">
		<div
			class="rounded-[4px] border-2 border-[#111110] bg-[#FAF7F0] px-6 py-4 font-mono text-sm font-bold shadow-[4px_4px_0_#111110]"
		>
			MENYIAPKAN SESI GAME...
		</div>
	</div>
{/if}