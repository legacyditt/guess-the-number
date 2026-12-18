<script lang="ts">
	import { cn, type WithElementRef } from "#lib/utils.js";
	import type { HTMLAttributes } from "svelte/elements";

	let {
		ref = $bindable(null),
		class: className,
		children,
		size = "default",
		...restProps
	}: WithElementRef<HTMLAttributes<HTMLDivElement>> & { size?: "default" | "sm" } = $props();
</script>

<div
	bind:this={ref}
	data-slot="card"
	data-size={size}
	class={cn(
		"bg-card text-card-foreground flex flex-col gap-4 rounded-[4px] border-2 border-[#111110] p-6 text-sm shadow-[6px_6px_0_#111110] data-[size=sm]:gap-3 data-[size=sm]:p-4 data-[size=sm]:shadow-[4px_4px_0_#111110]",
		className
	)}
	{...restProps}
>
	{@render children?.()}
</div>
