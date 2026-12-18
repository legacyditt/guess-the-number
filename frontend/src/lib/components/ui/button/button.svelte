<script lang="ts" module>
	import { type VariantProps, tv } from "tailwind-variants";
	import { cn, type WithElementRef } from "#lib/utils.js";
	import type { HTMLAnchorAttributes, HTMLButtonAttributes } from "svelte/elements";

	export const buttonVariants = tv({
		base: "inline-flex shrink-0 items-center justify-center gap-2 whitespace-nowrap rounded-[4px] border-2 border-[#111110] font-mono text-sm font-bold uppercase tracking-wider transition-transform duration-75 outline-none select-none cursor-pointer shadow-[4px_4px_0_#111110] hover:-translate-x-[1px] hover:-translate-y-[1px] hover:shadow-[5px_5px_0_#111110] active:translate-x-[3px] active:translate-y-[3px] active:shadow-none focus-visible:ring-2 focus-visible:ring-[#111110] focus-visible:ring-offset-2 disabled:pointer-events-none disabled:opacity-50 [&_svg]:pointer-events-none [&_svg]:shrink-0 [&_svg:not([class*='size-'])]:size-4",
		variants: {
			variant: {
				default: "bg-primary text-primary-foreground hover:bg-[#ff571a]",
				outline: "bg-background text-foreground hover:bg-secondary",
				secondary: "bg-secondary text-secondary-foreground hover:bg-[#d6d3c9]",
				ghost: "border-transparent shadow-none hover:border-[#111110] hover:bg-secondary hover:shadow-[2px_2px_0_#111110] active:translate-x-[1px] active:translate-y-[1px]",
				destructive: "bg-destructive text-destructive-foreground hover:bg-[#dc2626]",
				link: "border-transparent shadow-none text-primary underline-offset-4 hover:underline active:translate-x-0 active:translate-y-0",
			},
			size: {
				default: "h-11 px-5 py-2.5",
				xs: "h-7 px-2.5 text-xs shadow-[2px_2px_0_#111110]",
				sm: "h-9 px-3.5 text-xs shadow-[3px_3px_0_#111110]",
				lg: "h-12 px-7 text-base",
				icon: "size-11",
				"icon-xs": "size-7 shadow-[2px_2px_0_#111110]",
				"icon-sm": "size-9 shadow-[3px_3px_0_#111110]",
				"icon-lg": "size-12",
			},
		},
		defaultVariants: {
			variant: "default",
			size: "default",
		},
	});

	export type ButtonVariant = VariantProps<typeof buttonVariants>["variant"];
	export type ButtonSize = VariantProps<typeof buttonVariants>["size"];

	export type ButtonProps = WithElementRef<HTMLButtonAttributes> &
		WithElementRef<HTMLAnchorAttributes> & {
			variant?: ButtonVariant;
			size?: ButtonSize;
		};
</script>

<script lang="ts">
	let {
		class: className,
		variant = "default",
		size = "default",
		ref = $bindable(null),
		href = undefined,
		type = "button",
		disabled,
		children,
		...restProps
	}: ButtonProps = $props();
</script>

{#if href}
	<a
		bind:this={ref}
		data-slot="button"
		class={cn(buttonVariants({ variant, size }), className)}
		href={disabled ? undefined : href}
		aria-disabled={disabled}
		role={disabled ? "link" : undefined}
		tabindex={disabled ? -1 : undefined}
		{...restProps}
	>
		{@render children?.()}
	</a>
{:else}
	<button
		bind:this={ref}
		data-slot="button"
		class={cn(buttonVariants({ variant, size }), className)}
		{type}
		{disabled}
		{...restProps}
	>
		{@render children?.()}
	</button>
{/if}
