<script lang="ts">
	/**
	 * Displays remaining player attempts as Neo-Brutalist heart icons with a low-life pulse and loss flash.
	 */
	import { Heart } from '@lucide/svelte';

	interface Props {
		attemptsLeft: number;
		maxAttempts?: number;
	}

	let { attemptsLeft, maxAttempts = 10 }: Props = $props();

	let prevAttempts = $state<number | null>(null);
	let recentlyLostIndex = $state<number | null>(null);

	// Briefly highlight the heart that was just lost before dimming it
	$effect(() => {
		if (prevAttempts !== null && attemptsLeft < prevAttempts) {
			recentlyLostIndex = attemptsLeft;
			const timer = setTimeout(() => {
				recentlyLostIndex = null;
			}, 350);
			prevAttempts = attemptsLeft;
			return () => clearTimeout(timer);
		}
		prevAttempts = attemptsLeft;
	});

	const hearts = $derived(
		Array.from({ length: maxAttempts }, (_, index) => ({
			index,
			active: index < attemptsLeft,
			justLost: index === recentlyLostIndex
		}))
	);

	const isLowLife = $derived(attemptsLeft > 0 && attemptsLeft <= 2);
</script>

<div
	class="flex flex-col gap-2.5 rounded-[4px] border-2 border-[#111110] bg-secondary p-4"
	aria-label={`Sisa nyawa ${attemptsLeft} dari ${maxAttempts}`}
>
	<div class="flex items-center justify-between">
		<span class="text-xs font-bold tracking-widest uppercase">
			SISA NYAWA KAMU: {attemptsLeft} / {maxAttempts}
		</span>
		{#if isLowLife}
			<span class="animate-pulse text-xs font-bold tracking-wider text-destructive uppercase">
				KRITIS!
			</span>
		{/if}
	</div>

	<div class="flex flex-wrap items-center gap-2.5">
		{#each hearts as heart (heart.index)}
			<div
				class="transition-transform duration-200 {heart.justLost
					? 'scale-125'
					: heart.active
						? 'scale-100'
						: 'scale-90 opacity-60'} {heart.active && isLowLife ? 'animate-pulse' : ''}"
			>
				<Heart
					class="size-7 transition-colors duration-200"
					fill={heart.justLost ? '#FF4500' : heart.active ? '#EF4444' : '#D6D3C9'}
					stroke={heart.justLost ? '#EF4444' : heart.active ? '#111110' : '#888880'}
					strokeWidth={2}
				/>
			</div>
		{/each}
	</div>
</div>