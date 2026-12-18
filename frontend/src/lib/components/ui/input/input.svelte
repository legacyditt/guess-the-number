<script lang="ts">
	import { cn, type WithElementRef } from "#lib/utils.js";
	import type { HTMLInputAttributes, HTMLInputTypeAttribute } from "svelte/elements";

	type InputType = Exclude<HTMLInputTypeAttribute, "file">;

	type Props = WithElementRef<
		Omit<HTMLInputAttributes, "type"> &
			({ type: "file"; files?: FileList | null } | { type?: InputType; files?: undefined })
	>;

	let {
		ref = $bindable(null),
		value = $bindable(),
		type,
		files = $bindable(),
		class: className,
		"data-slot": dataSlot = "input",
		...restProps
	}: Props = $props();

	const baseClass =
		"h-12 w-full min-w-0 rounded-[4px] border-2 border-[#111110] bg-white px-4 py-2 font-mono text-base text-[#111110] transition-shadow outline-none placeholder:text-muted-foreground focus-visible:shadow-[3px_3px_0_#FF4500] aria-invalid:border-destructive aria-invalid:shadow-[3px_3px_0_#EF4444] disabled:pointer-events-none disabled:cursor-not-allowed disabled:bg-secondary disabled:opacity-60";
</script>

{#if type === "file"}
	<input
		bind:this={ref}
		data-slot={dataSlot}
		class={cn(baseClass, "file:inline-flex file:border-0 file:bg-transparent file:text-sm file:font-bold", className)}
		type="file"
		bind:files
		bind:value
		{...restProps}
	/>
{:else}
	<input
		bind:this={ref}
		data-slot={dataSlot}
		class={cn(baseClass, className)}
		{type}
		bind:value
		{...restProps}
	/>
{/if}