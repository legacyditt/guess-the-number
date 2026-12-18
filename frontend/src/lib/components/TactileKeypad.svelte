<script lang="ts">
	/**
	 * Tactile 0-9 and CLR keypad for quick touch or mouse number entry.
	 */
	import { Button } from '#lib/components/ui/button/index.js';

	interface Props {
		disabled?: boolean;
		onDigit: (digit: string) => void;
		onClear: () => void;
	}

	let { disabled = false, onDigit, onClear }: Props = $props();

	const digits = ['1', '2', '3', '4', '5', '6', '7', '8', '9', '0'];
</script>

<div class="flex flex-wrap gap-2.5" role="group" aria-label="Keypad angka cepat">
	{#each digits as digit (digit)}
		<Button
			variant="secondary"
			size="icon-lg"
			class="text-lg font-bold"
			{disabled}
			onclick={() => onDigit(digit)}
		>
			{digit}
		</Button>
	{/each}

	<Button
		variant="outline"
		size="lg"
		class="px-4 text-sm font-bold"
		{disabled}
		onclick={onClear}
	>
		CLR
	</Button>
</div>