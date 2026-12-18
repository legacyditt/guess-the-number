<script lang="ts">
	import { Tabs as TabsPrimitive } from "bits-ui";
	import { cn } from "#lib/utils.js";

	let {
		ref = $bindable(null),
		class: className,
		...restProps
	}: TabsPrimitive.TriggerProps = $props();
</script>

<TabsPrimitive.Trigger
	bind:ref
	data-slot="tabs-trigger"
	class={cn(
		"inline-flex h-full flex-1 cursor-pointer items-center justify-center gap-1.5 px-4 font-mono text-sm font-bold uppercase tracking-wider whitespace-nowrap text-[#111110] transition-colors outline-none select-none first:rounded-l-[2px] last:rounded-r-[2px] data-[state=active]:bg-[#111110] data-[state=active]:text-[#FAF7F0] hover:bg-[#d6d3c9] data-[state=active]:hover:bg-[#111110] focus-visible:ring-2 focus-visible:ring-[#FF4500] disabled:pointer-events-none disabled:opacity-50",
		className
	)}
	{...restProps}
/>