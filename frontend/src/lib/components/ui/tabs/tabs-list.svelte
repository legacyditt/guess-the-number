<script lang="ts" module>
	import { tv, type VariantProps } from "tailwind-variants";

		export const tabsListVariants = tv({
		base: "inline-flex h-11 w-full items-center justify-center rounded-[4px] border-2 border-[#111110] bg-secondary p-0 text-foreground",
		variants: {
			variant: {
				default: "bg-secondary",
				line: "gap-1 bg-transparent border-0",
			},
		},
		defaultVariants: {
			variant: "default",
		},
	});

	export type TabsListVariant = VariantProps<typeof tabsListVariants>["variant"];
</script>

<script lang="ts">
	import { Tabs as TabsPrimitive } from "bits-ui";
	import { cn } from "#lib/utils.js";

	let {
		ref = $bindable(null),
		variant = "default",
		class: className,
		...restProps
	}: TabsPrimitive.ListProps & {
		variant?: TabsListVariant;
	} = $props();
</script>

<TabsPrimitive.List
	bind:ref
	data-slot="tabs-list"
	data-variant={variant}
	class={cn(tabsListVariants({ variant }), className)}
	{...restProps}
/>
