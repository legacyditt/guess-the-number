<script lang="ts">
	/**
	 * Full Top-10 Neo-Brutalist scoreboard table with efficiency bars and back navigation.
	 */
	import { ArrowLeft, RefreshCw, Trophy } from '@lucide/svelte';
	import type { LeaderboardEntry } from '#lib/types/api.ts';
	import { Button } from '#lib/components/ui/button/index.js';
	import { Card } from '#lib/components/ui/card/index.js';

	interface Props {
		entries: LeaderboardEntry[];
		loading?: boolean;
		onBack: () => void;
		onRefresh: () => void;
	}

	let { entries, loading = false, onBack, onRefresh }: Props = $props();

	function formatTime(isoDate: string): string {
		const date = new Date(isoDate);
		if (Number.isNaN(date.getTime())) return isoDate;
		return date.toLocaleString('id-ID', {
			day: '2-digit',
			month: 'short',
			year: 'numeric',
			hour: '2-digit',
			minute: '2-digit'
		});
	}

	function efficiencyPct(usedAttempts: number): number {
		return Math.max(10, Math.min(100, (11 - usedAttempts) * 10));
	}
</script>

<div class="flex min-h-screen flex-col bg-background text-foreground">
	<!-- Top Chassis Bar -->
	<header
		class="flex flex-wrap items-center justify-between gap-3 border-b-2 border-[#111110] bg-[#111110] px-6 py-3.5 text-xs font-bold tracking-widest text-[#FAF7F0] uppercase"
	>
		<span>TEBAK ANGKA // PAPAN SKOR GLOBAL</span>
		<button
			type="button"
			onclick={onBack}
			class="inline-flex cursor-pointer items-center gap-1.5 text-[#FF4500] hover:underline"
		>
			<ArrowLeft class="size-3.5" />
			<span>[ &lt;- BALIK KE GAME ]</span>
		</button>
	</header>

	<main class="mx-auto flex w-full max-w-6xl flex-1 flex-col gap-6 p-6 sm:p-12">
		<div class="flex flex-wrap items-center justify-between gap-4">
			<div class="flex items-center gap-3">
				<Trophy class="size-8 text-[#FF4500]" />
				<h1 class="font-sans text-3xl font-black tracking-tight uppercase sm:text-4xl">
					PAPAN SKOR // TOP 10 PLAYER
				</h1>
			</div>

			<Button variant="outline" size="sm" onclick={onRefresh} disabled={loading}>
				<RefreshCw class="size-3.5 {loading ? 'animate-spin' : ''}" />
				<span>{loading ? 'MEMUAT...' : 'REFRESH SKOR'}</span>
			</Button>
		</div>

		<Card class="overflow-x-auto bg-white p-0">
			<table class="w-full min-w-[640px] border-collapse text-left font-mono text-sm">
				<thead>
					<tr class="border-b-2 border-[#111110] bg-[#111110] text-xs font-bold tracking-widest text-[#FAF7F0] uppercase">
						<th class="px-5 py-3.5">RANK</th>
						<th class="px-5 py-3.5">PLAYER</th>
						<th class="px-5 py-3.5">NYAWA TERPAKAI</th>
						<th class="px-5 py-3.5">EFISIENSI</th>
						<th class="px-5 py-3.5">WAKTU</th>
					</tr>
				</thead>
				<tbody>
					{#if entries.length === 0}
						<tr>
							<td colspan="5" class="px-5 py-8 text-center text-muted-foreground">
								Belum ada pemenang tercatat. Jadilah yang pertama!
							</td>
						</tr>
					{:else}
						{#each entries as entry, idx (`${entry.username}-${entry.finishedAt}-${idx}`)}
							<tr
								class="border-b border-[#111110] last:border-b-0 {idx === 0
									? 'bg-[#FFF3EB] font-bold'
									: idx % 2 === 1
										? 'bg-white'
										: 'bg-background'}"
							>
								<td class="px-5 py-4 font-bold">#{String(idx + 1).padStart(2, '0')}</td>
								<td class="px-5 py-4 font-bold">@{entry.username}</td>
								<td class="px-5 py-4">{String(entry.usedAttempts).padStart(2, '0')} / 10</td>
								<td class="px-5 py-4">
									<div class="flex items-center gap-2">
										<div class="h-3.5 w-28 border border-[#111110] bg-secondary">
											<div
												class="h-full {idx === 0 ? 'bg-[#FF4500]' : 'bg-[#111110]'}"
												style={`width: ${efficiencyPct(entry.usedAttempts)}%;`}
											></div>
										</div>
										<span class="text-xs font-bold">{efficiencyPct(entry.usedAttempts)}%</span>
									</div>
								</td>
								<td class="px-5 py-4 text-xs text-muted-foreground">
									{formatTime(entry.finishedAt)}
								</td>
							</tr>
						{/each}
					{/if}
				</tbody>
			</table>
		</Card>
	</main>
</div>