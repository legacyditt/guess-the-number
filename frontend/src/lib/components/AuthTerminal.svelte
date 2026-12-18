<script lang="ts">
	/**
	 * Split-chassis login and registration screen with a live top-3 leaderboard preview.
	 */
	import { ArrowRight, Trophy } from '@lucide/svelte';
	import { api, ApiError } from '#lib/api/client.ts';
	import type { AuthResponse, LeaderboardEntry } from '#lib/types/api.ts';
	import { Button } from '#lib/components/ui/button/index.js';
	import { Card } from '#lib/components/ui/card/index.js';
	import { Input } from '#lib/components/ui/input/index.js';
	import { Tabs, TabsList, TabsTrigger } from '#lib/components/ui/tabs/index.js';

	interface Props {
		topPlayers: LeaderboardEntry[];
		onSuccess: (auth: AuthResponse) => void;
	}

	let { topPlayers, onSuccess }: Props = $props();

	let mode = $state<'login' | 'register'>('login');
	let username = $state('');
	let password = $state('');
	let loading = $state(false);
	let errorMessage = $state<string | null>(null);

	async function handleSubmit(event: SubmitEvent) {
		event.preventDefault();
		errorMessage = null;

		const trimmedUser = username.trim();
		if (mode === 'register' && trimmedUser.length < 5) {
			errorMessage = 'Username minimal 5 karakter ya.';
			return;
		}
		if (mode === 'register' && password.length < 6) {
			errorMessage = 'Password minimal 6 karakter ya.';
			return;
		}

		loading = true;
		try {
			const payload = { username: trimmedUser, password };
			const auth =
				mode === 'login' ? await api.login(payload) : await api.register(payload);
			onSuccess(auth);
		} catch (err) {
			if (err instanceof ApiError) {
				errorMessage = err.message;
			} else {
				errorMessage = 'Gagal terhubung ke server. Pastikan backend berjalan.';
			}
		} finally {
			loading = false;
		}
	}
</script>

<div class="flex min-h-screen flex-col bg-background text-foreground">
	<!-- Top Hardware Bar -->
	<header
		class="flex flex-wrap items-center justify-between gap-2 border-b-2 border-[#111110] bg-[#111110] px-6 py-3.5 text-xs font-bold tracking-widest text-[#FAF7F0] uppercase"
	>
		<span>TEBAK ANGKA // 1 - 100</span>
		<span class="text-[#FF4500]">SIAP MAIN • MODE SERU</span>
	</header>

	<!-- Split Chassis Body -->
	<main class="grid flex-1 grid-cols-1 lg:grid-cols-12">
		<!-- Left Editorial Poster -->
		<section
			class="flex flex-col justify-between gap-10 border-b-2 border-[#111110] p-8 lg:col-span-7 lg:border-r-2 lg:border-b-0 lg:p-16"
		>
			<div class="flex flex-col gap-4">
				<span class="text-xs font-bold tracking-[0.2em] text-[#C23600] uppercase">
					[01] // MINI GAME SERU
				</span>
				<h1
					class="font-sans text-6xl leading-[0.92] font-black tracking-tighter text-[#111110] uppercase sm:text-7xl xl:text-8xl"
				>
					TEBAK<br />ANGKANYA!
				</h1>
				<p class="max-w-xl text-sm leading-relaxed text-muted-foreground sm:text-base">
					Range: <strong class="text-foreground">1 - 100</strong> &nbsp;|&nbsp;
					<strong class="text-foreground">10 Nyawa</strong> &nbsp;|&nbsp;
					Tebak cepat, masuk leaderboard!
				</p>
			</div>

			<!-- Live Top 3 Preview -->
			<Card size="sm" class="bg-secondary">
				<div class="flex items-center gap-2 text-xs font-bold tracking-widest uppercase">
					<Trophy class="size-4 text-[#FF4500]" />
					<span>TOP PLAYER HARI INI // LEADERBOARD</span>
				</div>

				{#if topPlayers.length === 0}
					<p class="text-sm text-muted-foreground">
						Belum ada skor hari ini. Jadilah juara pertama!
					</p>
				{:else}
					<div class="flex flex-col gap-2 text-sm">
						{#each topPlayers.slice(0, 3) as entry, idx (`${entry.username}-${idx}`)}
							<div class="flex items-center justify-between border-b border-[#111110]/20 pb-1.5 last:border-0 last:pb-0">
								<span class="font-bold">
									0{idx + 1} &nbsp; @{entry.username}
								</span>
								<span class="font-bold">
									{entry.usedAttempts} TEBAKAN
								</span>
							</div>
						{/each}
					</div>
				{/if}
			</Card>
		</section>

		<!-- Right Auth Module -->
		<section class="flex items-center justify-center bg-secondary p-6 sm:p-12 lg:col-span-5">
			<Card class="w-full max-w-md bg-background p-7">
				<Tabs bind:value={mode} class="w-full">
					<TabsList class="mb-6">
						<TabsTrigger value="login">MASUK</TabsTrigger>
						<TabsTrigger value="register">DAFTAR AKUN</TabsTrigger>
					</TabsList>
				</Tabs>

				<form onsubmit={handleSubmit} class="flex flex-col gap-5">
					<div class="flex flex-col gap-2">
						<label for="auth-username" class="text-xs font-bold tracking-wider uppercase">
							USERNAME
						</label>
						<Input
							id="auth-username"
							type="text"
							placeholder="contoh: didit_player"
							bind:value={username}
							autocomplete="username"
							required
						/>
					</div>

					<div class="flex flex-col gap-2">
						<label for="auth-password" class="text-xs font-bold tracking-wider uppercase">
							PASSWORD
						</label>
						<Input
							id="auth-password"
							type="password"
							placeholder="••••••••••••"
							bind:value={password}
							autocomplete={mode === 'login' ? 'current-password' : 'new-password'}
							required
						/>
					</div>

					{#if errorMessage}
						<div
							role="alert"
							class="animate-nb-shake rounded-[4px] border-2 border-[#EF4444] bg-[#450A0A] px-4 py-2.5 text-xs font-bold text-[#FCA5A5]"
						>
							{errorMessage}
						</div>
					{/if}

					<Button type="submit" size="lg" class="w-full" disabled={loading}>
						{#if loading}
							MEMPROSES...
						{:else}
							<span>{mode === 'login' ? 'MULAI MAIN' : 'DAFTAR & MAIN'}</span>
							<ArrowRight class="size-4" />
						{/if}
					</Button>
				</form>

				<p class="mt-2 text-center text-[11px] text-muted-foreground">
					Login aman pakai JWT &bull; Leaderboard bisa dilihat siapa saja
				</p>
			</Card>
		</section>
	</main>
</div>