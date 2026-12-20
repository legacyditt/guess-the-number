<script lang="ts">
	/**
	 * Main interactive game arena combining active guessing, FPS damage feedback, SFX, and shortcuts.
	 */
	import { onMount } from 'svelte';
	import {
		ArrowDown,
		ArrowUp,
		LogOut,
		Plus,
		Trophy,
		Volume2,
		VolumeX
	} from '@lucide/svelte';
	import DamageVignette from '#lib/components/DamageVignette.svelte';
	import GameResultPanel from '#lib/components/GameResultPanel.svelte';
	import HeartLives from '#lib/components/HeartLives.svelte';
	import TactileKeypad from '#lib/components/TactileKeypad.svelte';
	import { api, ApiError } from '#lib/api/client.ts';
	import type { GameState, LeaderboardEntry } from '#lib/types/api.ts';
	import { computeSearchWindow, type GuessEntry } from '#lib/utils/game-range.ts';
	import { isMuted, setMuted, playClick, playLost, playWin, playWrong } from '#lib/utils/sound.ts';
	import { Badge } from '#lib/components/ui/badge/index.js';
	import { Button } from '#lib/components/ui/button/index.js';
	import { Card } from '#lib/components/ui/card/index.js';
	import { Input } from '#lib/components/ui/input/index.js';

	interface Props {
		username: string;
		token: string;
		game: GameState;
		topPlayers: LeaderboardEntry[];
		onGameChange: (game: GameState) => void;
		onNewGame: () => void;
		onOpenLeaderboard: () => void;
		onLogout: () => void;
	}

	let {
		username,
		token,
		game,
		topPlayers,
		onGameChange,
		onNewGame,
		onOpenLeaderboard,
		onLogout
	}: Props = $props();

	let guessInput = $state('');
	let history = $state<GuessEntry[]>([]);
	let loading = $state(false);
	let errorMessage = $state<string | null>(null);
	let shakeScreen = $state(false);
	let flashKey = $state(0);
	let sfxMuted = $state(false);
	let lastGameId = '';

	onMount(() => {
		sfxMuted = isMuted();
	});

	// Reset local guess history only when the backend issues a different gameId
	$effect(() => {
		if (game.gameId !== lastGameId) {
			lastGameId = game.gameId;
			history = [];
			guessInput = '';
			errorMessage = null;
		}
	});

	const searchWindow = $derived(computeSearchWindow(game.min, game.max, history));
	const lastGuess = $derived(history[0] ?? null);
	const isWon = $derived(game.status.toLowerCase() === 'won');
	const isLost = $derived(game.status.toLowerCase() === 'lost');
	const isFinished = $derived(isWon || isLost);
	const isLowLife = $derived(!isFinished && game.attemptsLeft > 0 && game.attemptsLeft <= 2);

	const windowLeftPct = $derived(((searchWindow.low - game.min) / (game.max - game.min + 1)) * 100);
	const windowWidthPct = $derived((searchWindow.candidates / (game.max - game.min + 1)) * 100);

	function toggleSfx() {
		sfxMuted = !sfxMuted;
		setMuted(sfxMuted);
		if (!sfxMuted) playClick();
	}

	function triggerShake() {
		shakeScreen = false;
		requestAnimationFrame(() => {
			shakeScreen = true;
		});
	}

	function handleDigit(digit: string) {
		playClick();
		const current = String(guessInput ?? '');
		if (current.length >= 3) return;
		guessInput = current === '0' ? digit : `${current}${digit}`;
	}

	function handleClear() {
		playClick();
		guessInput = '';
		errorMessage = null;
	}

	function handleGlobalKeydown(event: KeyboardEvent) {
		if (isFinished || loading) return;
		const target = event.target as HTMLElement | null;
		if (target && (target.tagName === 'INPUT' || target.tagName === 'TEXTAREA')) {
			return;
		}

		if (event.key >= '0' && event.key <= '9') {
			event.preventDefault();
			handleDigit(event.key);
		} else if (event.key === 'Backspace') {
			event.preventDefault();
			playClick();
			guessInput = String(guessInput ?? '').slice(0, -1);
		} else if (event.key === 'Escape') {
			event.preventDefault();
			handleClear();
		} else if (event.key === 'Enter' && String(guessInput ?? '').trim() !== '') {
			event.preventDefault();
			void submitGuess();
		}
	}

	async function submitGuess(event?: SubmitEvent) {
		event?.preventDefault();
		errorMessage = null;

		const parsed = Number.parseInt(String(guessInput ?? ''), 10);
		if (Number.isNaN(parsed) || parsed < game.min || parsed > game.max) {
			errorMessage = `Masukkan angka antara ${game.min} sampai ${game.max}.`;
			playWrong();
			triggerShake();
			return;
		}

		loading = true;
		try {
			const updated = await api.makeGuess(token, game.gameId, parsed);
			const won = updated.status.toLowerCase() === 'won';
			const lost = updated.status.toLowerCase() === 'lost';
			const hint = won
				? 'win'
				: updated.message.toLowerCase().includes('rendah')
					? 'low'
					: 'high';

			history = [{ guess: parsed, hint }, ...history];
			guessInput = '';
			onGameChange(updated);

			if (won) {
				playWin();
			} else if (lost) {
				flashKey += 1;
				playLost();
			} else {
				flashKey += 1;
				playWrong();
				triggerShake();
			}
		} catch (err) {
			errorMessage =
				err instanceof ApiError ? err.message : 'Gagal mengirim tebakan. Coba lagi.';
			playWrong();
			triggerShake();
		} finally {
			loading = false;
		}
	}
</script>

<svelte:window onkeydown={handleGlobalKeydown} />

<DamageVignette {flashKey} lowLife={isLowLife} />

<div class="flex min-h-screen flex-col bg-background text-foreground">
	<!-- Top Chassis Bar -->
	<header
		class="flex flex-wrap items-center justify-between gap-3 border-b-2 border-[#111110] bg-[#111110] px-6 py-3 text-xs font-bold tracking-widest text-[#FAF7F0] uppercase"
	>
		<span>TEBAK ANGKA // HAI, @{username}</span>
		<div class="flex items-center gap-3">
			{#if isWon}
				<Badge>YEAY! MENANG!</Badge>
			{:else if isLost}
				<Badge variant="destructive">NYAWA HABIS: 0/10</Badge>
			{:else}
				<Badge>NYAWA: {game.attemptsLeft}/10 ♥</Badge>
			{/if}

			<button
				type="button"
				onclick={toggleSfx}
				aria-label={sfxMuted ? 'Nyalakan efek suara' : 'Matikan efek suara'}
				class="inline-flex cursor-pointer items-center gap-1.5 text-[#FAF7F0] hover:text-[#FF4500]"
			>
				{#if sfxMuted}
					<VolumeX class="size-3.5 text-[#888880]" />
					<span>[ SFX: OFF ]</span>
				{:else}
					<Volume2 class="size-3.5 text-[#00A859]" />
					<span>[ SFX: ON ]</span>
				{/if}
			</button>

			<button
				type="button"
				onclick={onLogout}
				class="inline-flex cursor-pointer items-center gap-1.5 text-[#FAF7F0] hover:text-[#FF4500]"
			>
				<LogOut class="size-3.5" />
				<span>[ KELUAR ]</span>
			</button>
		</div>
	</header>

	{#if isFinished}
		<GameResultPanel
			outcome={isWon ? 'Won' : 'Lost'}
			secretNumber={game.secretNumber ?? lastGuess?.guess ?? 0}
			usedAttempts={game.usedAttempts ?? history.length}
			{onNewGame}
			{onOpenLeaderboard}
		/>
	{:else}
		<!-- 02_Game_Arena_Active -->
		<main class="grid flex-1 grid-cols-1 lg:grid-cols-12">
			<!-- Left Main Console Deck -->
			<section
				class="flex flex-col gap-6 border-b-2 border-[#111110] p-6 lg:col-span-8 lg:border-r-2 lg:border-b-0 lg:p-10"
			>
				<HeartLives attemptsLeft={game.attemptsLeft} maxAttempts={10} />

				<!-- Phosphor Readout Screen -->
				<div
					class="flex flex-col items-center justify-center gap-3 rounded-[4px] border-2 border-[#111110] bg-[#111110] p-8 text-center shadow-[4px_4px_0_#111110] {shakeScreen
						? 'animate-nb-shake'
						: ''}"
				>
					<span class="text-xs font-bold tracking-[0.2em] text-[#888880] uppercase">
						{lastGuess
							? `TEBAKAN TERAKHIR KAMU // PERCOBAAN #${history.length}`
							: `SIAP MENEBAK // RANGE ${game.min} - ${game.max}`}
					</span>
					<div class="text-7xl font-black tracking-widest text-[#FF4500] sm:text-8xl">
						{lastGuess ? String(lastGuess.guess).padStart(3, '0') : '---'}
					</div>
					<p class="text-sm font-bold tracking-wider text-[#F59E0B] uppercase sm:text-base">
						{game.message || 'MASUKKAN ANGKA PERTAMAMU!'}
					</p>
				</div>

				<!-- Narrowed Search Window -->
				<div class="flex flex-col gap-2.5 rounded-[4px] border-2 border-[#111110] bg-secondary p-4">
					<div class="flex flex-wrap items-center justify-between gap-2">
						<span class="text-xs font-bold tracking-wider uppercase">
							AREA TARGET SAAT INI: [ {searchWindow.low} — {searchWindow.high} ] (TINGGAL{' '}
							{searchWindow.candidates} ANGKA)
						</span>
						{#if searchWindow.candidates <= 10}
							<span class="rounded-[2px] border border-[#111110] bg-[#FF4500] px-2 py-0.5 text-[11px] font-bold text-[#111110] uppercase">
								TINGGAL DIKIT LAGI!
							</span>
						{/if}
					</div>
					<div class="relative h-5 w-full overflow-hidden rounded-[2px] border border-[#111110] bg-[#C8C5BC]">
						<div
							class="absolute top-0 h-full bg-[#FF4500] transition-all duration-300"
							style={`left: ${windowLeftPct}%; width: ${windowWidthPct}%;`}
						></div>
					</div>
				</div>

				<!-- Input + Submit -->
				<form onsubmit={submitGuess} class="flex flex-col gap-3 sm:flex-row">
					<Input
						type="number"
						min={game.min}
						max={game.max}
						placeholder={`Masukkan angka (${game.min}-${game.max})...`}
						bind:value={guessInput}
						disabled={loading || isFinished}
						class="h-12 flex-1 text-2xl font-bold"
					/>
					<Button type="submit" size="lg" disabled={loading || isFinished}>
						{loading ? 'MENGIRIM...' : 'TEBAK SEKARANG! ↵'}
					</Button>
				</form>

				{#if errorMessage}
					<p class="text-xs font-bold text-destructive">{errorMessage}</p>
				{/if}

				<TactileKeypad
					disabled={loading || isFinished}
					onDigit={handleDigit}
					onClear={handleClear}
				/>
			</section>

			<!-- Right Telemetry Rail -->
			<aside class="flex flex-col gap-6 bg-secondary p-6 lg:col-span-4 lg:p-8">
				<Card size="sm" class="bg-background">
					<span class="text-xs font-bold tracking-widest uppercase">
						RIWAYAT TEBAKAN KAMU
					</span>
					{#if history.length === 0}
						<p class="text-xs text-muted-foreground">
							Belum ada tebakan. Mulai dari angka tengah (misal 50)!
						</p>
					{:else}
						<ul class="flex max-h-56 flex-col gap-2 overflow-y-auto text-sm">
							{#each history as item, idx (`${item.guess}-${history.length - idx}`)}
								<li class="flex items-center justify-between border-b border-[#111110]/15 pb-1.5 last:border-0">
									<span class="font-bold">
										#{history.length - idx} &nbsp; Angka {item.guess}
									</span>
									<span
										class="inline-flex items-center gap-1 font-bold {item.hint === 'high'
											? 'text-[#9A3412]'
											: 'text-[#111110]'}"
									>
										{#if item.hint === 'high'}
											Terlalu Tinggi <ArrowDown class="size-3.5" />
										{:else}
											Terlalu Rendah <ArrowUp class="size-3.5" />
										{/if}
									</span>
								</li>
							{/each}
						</ul>
					{/if}
				</Card>

				<Card size="sm" class="bg-background">
					<div class="flex items-center justify-between">
						<span class="inline-flex items-center gap-1.5 text-xs font-bold tracking-widest uppercase">
							<Trophy class="size-3.5 text-[#FF4500]" />
							PAPAN SKOR // TOP PLAYER
						</span>
						<button
							type="button"
							onclick={onOpenLeaderboard}
							class="cursor-pointer text-xs font-bold text-primary underline-offset-4 hover:underline"
						>
							SEMUA ->
						</button>
					</div>

					<div class="flex flex-col gap-2 text-xs sm:text-sm">
						{#each topPlayers.slice(0, 5) as entry, idx (`${entry.username}-${idx}`)}
							<div class="flex items-center justify-between">
								<span class="font-bold">0{idx + 1} @{entry.username}</span>
								<span>{entry.usedAttempts} Tebakan</span>
							</div>
						{/each}
					</div>
				</Card>

				<Button variant="outline" size="lg" class="w-full" onclick={onNewGame}>
					<Plus class="size-4" />
					<span>MAIN GAME BARU</span>
				</Button>
			</aside>
		</main>
	{/if}
</div>