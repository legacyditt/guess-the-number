<script lang="ts">
	/**
	 * Full-screen Neo-Brutalist result panel for both Won and Lost game outcomes.
	 */
	import { Plus, RotateCcw } from '@lucide/svelte';
	import { Button } from '#lib/components/ui/button/index.js';
	import { Card } from '#lib/components/ui/card/index.js';

	interface Props {
		outcome: 'Won' | 'Lost';
		secretNumber: number;
		usedAttempts: number;
		onNewGame: () => void;
		onOpenLeaderboard: () => void;
	}

	let { outcome, secretNumber, usedAttempts, onNewGame, onOpenLeaderboard }: Props = $props();

	const isWon = $derived(outcome === 'Won');
	const formattedSecret = $derived(String(secretNumber).padStart(3, '0'));
</script>

<main class="flex flex-1 flex-col items-center justify-center gap-8 p-6 sm:p-12">
	<Card
		class="w-full max-w-3xl border-[3px] p-10 text-center {isWon
			? 'border-[#00A859] bg-[#052E16]'
			: 'border-[#EF4444] bg-[#450A0A]'}"
	>
		<span
			class="text-xs font-bold tracking-[0.2em] uppercase {isWon
				? 'text-[#00A859]'
				: 'text-[#FCA5A5]'}"
		>
			{isWon
				? '[WIN] // ANGKA RAHASIA BERHASIL DITEBAK!'
				: '[GAME OVER] // 10 NYAWA TELAH HABIS'}
		</span>

		<div
			class="my-4 text-7xl font-black tracking-widest sm:text-8xl {isWon
				? 'text-[#34D399]'
				: 'text-[#EF4444]'}"
		>
			{formattedSecret}
		</div>

		<p class="text-sm font-bold tracking-wider text-[#FAF7F0] uppercase sm:text-base">
			{#if isWon}
				KEREN! KAMU KETEMU DALAM {usedAttempts} PERCOBAAN &bull; SKOR MASUK LEADERBOARD
			{:else}
				YAH, NYAWA HABIS! ANGKA RAHASIANYA ADALAH {secretNumber}
			{/if}
		</p>
	</Card>

	<div class="flex flex-wrap items-center justify-center gap-4">
		<Button size="lg" onclick={onNewGame}>
			{#if isWon}
				<Plus class="size-4" />
				<span>+ MAIN LAGI YUK!</span>
			{:else}
				<RotateCcw class="size-4" />
				<span>+ COBA LAGI YUK!</span>
			{/if}
		</Button>
		<Button variant="outline" size="lg" onclick={onOpenLeaderboard}>
			<span>LIHAT LEADERBOARD -></span>
		</Button>
	</div>
</main>