<script lang="ts">
	/**
	 * FPS-style screen-edge red vignette flash on life loss and subtle danger frame on low HP.
	 */
	interface Props {
		flashKey: number;
		lowLife?: boolean;
	}

	let { flashKey, lowLife = false }: Props = $props();
</script>

{#if lowLife}
	<div
		aria-hidden="true"
		class="pointer-events-none fixed inset-0 z-40 shadow-[inset_0_0_48px_rgba(239,68,68,0.28)]"
	></div>
{/if}

{#if flashKey > 0}
	{#key flashKey}
		<div
			aria-hidden="true"
			class="animate-nb-damage pointer-events-none fixed inset-0 z-50"
			style="background: radial-gradient(circle, transparent 55%, rgba(239, 68, 68, 0.42) 100%);"
		></div>
	{/key}
{/if}