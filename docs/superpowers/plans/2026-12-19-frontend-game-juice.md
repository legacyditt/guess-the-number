# Guess The Number — Game Juice & UX Polish Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Add tactile FPS-style damage feedback, zero-asset Web Audio synth SFX with mute toggle, global keyboard shortcuts, proximity narrowing hint, and `prefers-reduced-motion` accessibility guards to the Neo-Brutalist frontend.

**Architecture:** Isolate Web Audio synthesis in a pure `$lib/utils/sound.ts` module (persisting mute preference in `localStorage`), add a reusable `DamageVignette.svelte` overlay + reduced-motion CSS in `layout.css`, and wire keyboard shortcuts + proximity hint into `GameArena.svelte` and `HeartLives.svelte`.

**Tech Stack:** Svelte 5 (runes), Tailwind CSS v4, Web Audio API (`AudioContext`), `@lucide/svelte`, Vitest.

**Recommended Branch:** `git checkout main && git pull && git checkout -b feat/frontend-game-juice`

---

## File Structure

- `frontend/src/routes/layout.css` — Add `@keyframes nb-damage-flash` and `@media (prefers-reduced-motion: reduce)` guard
- `frontend/src/lib/utils/sound.ts` — Web Audio API retro synth (`playClick`, `playWrong`, `playWin`, `playLost`) + mute toggle state
- `frontend/src/lib/utils/sound.test.ts` — Unit tests for mute persistence & safe no-op when `AudioContext` is unavailable
- `frontend/src/lib/components/DamageVignette.svelte` — Fixed FPS red vignette flash (`~300ms`) + low-HP (`<= 2` lives) inset danger border
- `frontend/src/lib/components/HeartLives.svelte` — Highlight newly lost heart briefly before dimming
- `frontend/src/lib/components/GameResultPanel.svelte` — Fire dual-cannon Neo-Brutalist `canvas-confetti` celebration on win (`zIndex: 9999`, `disableForReducedMotion: true`)
- `frontend/src/lib/components/GameArena.svelte` — Integrate `DamageVignette`, SFX calls + `[ SFX: ON/OFF ]` header toggle, global `svelte:window` keyboard shortcuts (`0–9`, `Backspace`, `Escape`), and `TINGGAL DIKIT LAGI!` proximity badge (`candidates <= 10`)

---

### Task 1: Reduced-Motion Guard & Damage Flash Keyframes

**Files:**
- Modify: `frontend/src/routes/layout.css`

- [ ] **Step 1: Add `@keyframes nb-damage-flash` and `@media (prefers-reduced-motion: reduce)` to `frontend/src/routes/layout.css`**

```css
@keyframes nb-damage-flash {
	0% { opacity: 0.95; }
	100% { opacity: 0; }
}

.animate-nb-damage {
	animation: nb-damage-flash 320ms ease-out forwards;
}

@media (prefers-reduced-motion: reduce) {
	.animate-nb-shake,
	.animate-nb-damage,
	.animate-pulse {
		animation: none !important;
	}
}
```

- [ ] **Step 2: Verify build**

Run: `cd frontend; npm run build`
Expected: Vite build succeeds with zero errors.

- [ ] **Step 3: Commit**

```powershell
git add frontend/src/routes/layout.css
git commit -m "style(frontend): add FPS damage flash keyframes and reduced-motion guard"
```

---

### Task 2: Web Audio API Retro Synth (`sound.ts`) with TDD

**Files:**
- Create: `frontend/src/lib/utils/sound.ts`
- Test: `frontend/src/lib/utils/sound.test.ts`

- [ ] **Step 1: Write failing test in `frontend/src/lib/utils/sound.test.ts`**

```ts
import { describe, it, expect, beforeEach } from 'vitest';
import { isMuted, setMuted, playClick, playWrong, playWin, playLost } from './sound';

describe('sound utility', () => {
	beforeEach(() => {
		setMuted(false);
	});

	it('toggles muted state cleanly', () => {
		expect(isMuted()).toBe(false);
		setMuted(true);
		expect(isMuted()).toBe(true);
	});

	it('does not throw when AudioContext is unavailable in SSR/node', () => {
		expect(() => {
			playClick();
			playWrong();
			playWin();
			playLost();
		}).not.toThrow();
	});
});
```

- [ ] **Step 2: Run test to verify it fails**

Run: `cd frontend; npm test`
Expected: FAIL (`Cannot find module './sound'`).

- [ ] **Step 3: Implement `frontend/src/lib/utils/sound.ts`**

```ts
/**
 * Zero-asset Web Audio API synthesizer for Neo-Brutalist tactile game sound effects.
 */

const MUTE_STORAGE_KEY = 'gtn_sfx_muted';
let mutedCache: boolean | null = null;
let sharedCtx: AudioContext | null = null;

function getAudioContext(): AudioContext | null {
	if (typeof window === 'undefined') return null;
	const Ctx = window.AudioContext ?? (window as unknown as { webkitAudioContext?: typeof AudioContext }).webkitAudioContext;
	if (!Ctx) return null;
	if (!sharedCtx) sharedCtx = new Ctx();
	if (sharedCtx.state === 'suspended') void sharedCtx.resume();
	return sharedCtx;
}

/**
 * Returns whether game sound effects are currently muted.
 */
export function isMuted(): boolean {
	if (mutedCache !== null) return mutedCache;
	if (typeof localStorage === 'undefined') return false;
	mutedCache = localStorage.getItem(MUTE_STORAGE_KEY) === 'true';
	return mutedCache;
}

/**
 * Updates and persists the mute preference in localStorage.
 */
export function setMuted(muted: boolean): void {
	mutedCache = muted;
	if (typeof localStorage !== 'undefined') {
		localStorage.setItem(MUTE_STORAGE_KEY, String(muted));
	}
}

function playTone(
	freq: number,
	durationSec: number,
	type: OscillatorType = 'triangle',
	gainPeak = 0.08,
	delaySec = 0,
	endFreq?: number
): void {
	if (isMuted()) return;
	const ctx = getAudioContext();
	if (!ctx) return;

	const start = ctx.currentTime + delaySec;
	const osc = ctx.createOscillator();
	const gain = ctx.createGain();

	osc.type = type;
	osc.frequency.setValueAtTime(freq, start);
	if (endFreq !== undefined) {
		osc.frequency.exponentialRampToValueAtTime(Math.max(20, endFreq), start + durationSec);
	}

	gain.gain.setValueAtTime(0.0001, start);
	gain.gain.exponentialRampToValueAtTime(gainPeak, start + 0.01);
	gain.gain.exponentialRampToValueAtTime(0.0001, start + durationSec);

	osc.connect(gain);
	gain.connect(ctx.destination);
	osc.start(start);
	osc.stop(start + durationSec + 0.02);
}

/** Short mechanical click for keypad and button presses. */
export function playClick(): void {
	playTone(620, 0.035, 'triangle', 0.06);
}

/** Low thud played when a guess is wrong. */
export function playWrong(): void {
	playTone(150, 0.14, 'sawtooth', 0.07, 0, 85);
}

/** Ascending arpeggio chime played on win. */
export function playWin(): void {
	const notes = [523.25, 659.25, 783.99, 1046.5];
	notes.forEach((n, idx) => playTone(n, 0.14, 'triangle', 0.08, idx * 0.08));
}

/** Descending tone played on game over. */
export function playLost(): void {
	const notes = [392.0, 329.63, 261.63];
	notes.forEach((n, idx) => playTone(n, 0.18, 'sawtooth', 0.06, idx * 0.12));
}
```

- [ ] **Step 4: Run test & check**

Run: `cd frontend; npm test; npm run check`
Expected: PASS (all tests) and `0 errors`.

- [ ] **Step 5: Commit**

```powershell
git add frontend/src/lib/utils/sound.ts frontend/src/lib/utils/sound.test.ts
git commit -m "feat(frontend): add Web Audio retro synth sound utility with mute toggle"
```

---

### Task 3: FPS Damage Vignette & Heart Loss Flash

**Files:**
- Create: `frontend/src/lib/components/DamageVignette.svelte`
- Modify: `frontend/src/lib/components/HeartLives.svelte`

- [ ] **Step 1: Create `frontend/src/lib/components/DamageVignette.svelte`**

```svelte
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
```

- [ ] **Step 2: Enhance `HeartLives.svelte` to briefly highlight newly lost heart**
  - Track `prevAttempts` in `$effect`; when `attemptsLeft < prevAttempts`, store `recentlyLostIndex = attemptsLeft` for `350ms` and render `scale-125` + bright `#EF4444` ring on that heart before it dims.

- [ ] **Step 3: Run `npm run check`**
  Expected: `0 errors`.

- [ ] **Step 4: Commit**

```powershell
git add frontend/src/lib/components/DamageVignette.svelte frontend/src/lib/components/HeartLives.svelte
git commit -m "feat(frontend): add FPS DamageVignette overlay and heart-loss flash"
```

---

### Task 4: Wire Sound, Vignette, Keyboard Shortcuts & Proximity Hint into `GameArena.svelte`

**Files:**
- Modify: `frontend/src/lib/components/GameArena.svelte`

- [ ] **Step 1: Add `DamageVignette`, `sfxMuted` state + `[ SFX: ON/OFF ]` button in Top Bar, `flashKey` increment on wrong guess, and `playClick`/`playWrong`/`playWin`/`playLost` calls**
- [ ] **Step 2: Add `<svelte:window onkeydown={handleGlobalKeydown} />` for `0–9`, `Backspace`, `Escape` (skipping when an `INPUT` or `TEXTAREA` is already focused so double-typing never happens)**
- [ ] **Step 3: Add `TINGGAL DIKIT LAGI!` badge inside `AREA TARGET SAAT INI` when `searchWindow.candidates <= 10`**
- [ ] **Step 4: Move & upgrade `canvas-confetti` to `GameResultPanel.svelte` (`onMount` when `isWon` is true, firing dual left/right cannons with Neo-Brutalist colors `['#FF4500', '#00A859', '#34D399', '#F59E0B', '#111110']`, `zIndex: 9999`, `disableForReducedMotion: true`)**
- [ ] **Step 5: Verify all checks & build**

Run: `cd frontend; npm run check; npm test; npm run build`
Expected: `0 errors`, all tests pass, build succeeds.

- [ ] **Step 5: Commit**

```powershell
git add frontend/src/lib/components/GameArena.svelte
git commit -m "feat(frontend): integrate game juice, SFX toggle, keyboard shortcuts, and proximity hint"
```

