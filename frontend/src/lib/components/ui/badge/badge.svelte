<script lang="ts" module>
	import { type VariantProps, tv } from "tailwind-variants";

		export const badgeVariants = tv({
		base: "inline-flex w-fit shrink-0 items-center justify-center gap-1.5 overflow-hidden whitespace-nowrap rounded-[4px] border-2 border-[#111110] px-2.5 py-1 font-mono text-xs font-bold uppercase tracking-wider transition-colors [&>svg]:size-3.5 [&>svg]:pointer-events-none",
		variants: {
			variant: {
				default: "bg-[#111110] text-[#00A859]",
				secondary: "bg-secondary text-foreground",
				destructive: "bg-[#450A0A] text-[#FCA5A5] border-[#EF4444]",
				outline: "bg-background text-foreground",
				ghost: "border-transparent bg-transparent text-foreground",
				link: "border-transparent text-primary underline-offset-4 hover:underline",
			},
		},
		defaultVariants: {
			variant: "default",
		},
	});

	export type BadgeVariant = VariantProps<typeof badgeVariants>["variant"];
</script>

<script lang="ts">
	import { cn, type WithElementRef } from "#lib/utils.js";
	import type { HTMLAnchorAttributes } from "svelte/elements";

	let {
		ref = $bindable(null),
		href,
		class: className,
		variant = "default",
		children,
		...restProps
	}: WithElementRef<HTMLAnchorAttributes> & {
		variant?: BadgeVariant;
	} = $props();
</script>

<svelte:element
	this={href ? "a" : "span"}
	bind:this={ref}
	data-slot="badge"
	{href}
	class={cn(badgeVariants({ variant }), className)}
	{...restProps}
>
	{@render children?.()}
</svelte:element>
