# Guess The Number — Neo-Brutalist Frontend Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Build the anti-mainstream Neo-Brutalist UI for Guess The Number in SvelteKit using `shadcn-svelte` customized to match `design/guess-the-number-ui.figcraft`, connected to the existing .NET API v1 (`auth` & `game` endpoints).

**Architecture:** SvelteKit 3 + Svelte 5 (runes mode) + Tailwind CSS v4 + `shadcn-svelte` components customized with Neo-Brutalist tokens (`#FAF7F0` Bone, `#111110` Carbon, `#FF4500` Signal Orange, `2px` solid borders, `4px 4px 0` hard offset shadows, `4px` radius). State & API calls live in `$lib/api/` and `$lib/stores/` with thin route views in `src/routes/`.

**Tech Stack:** Svelte 5, SvelteKit, Tailwind CSS v4 (`@tailwindcss/vite`), `shadcn-svelte`, `@lucide/svelte`, `canvas-confetti`, Vitest (unit tests for pure game helpers & API client).

---

## File Structure

- `design/guess-the-number-ui.figcraft` — Approved FigCraft visual spec (commit first on `design/frontend-ui`)
- `frontend/src/routes/layout.css` — Neo-Brutalist CSS variables (`:root`, `@theme inline`) + `.nb-box`, `.nb-press` utilities
- `frontend/src/lib/components/ui/*` — `shadcn-svelte` components (`button`, `card`, `input`, `tabs`, `badge`) re-skinned to Neo-Brutalism
- `frontend/src/lib/types/api.ts` — TypeScript contracts matching `ApiResponse<T>`, `AuthResponseDto`, `GameDto`, `LeaderboardEntryDto`
- `frontend/src/lib/api/client.ts` — Typed `fetch` wrapper with JWT header injection and `ApiResponse<T>` error unwrapping
- `frontend/src/lib/utils/game-range.ts` — Pure helper computing narrowed `[min, max]` window & candidate count from guess history
- `frontend/src/lib/components/HeartLives.svelte` — 10-heart life bar with Svelte `scale` transition + low-life pulse
- `frontend/src/lib/components/TactileKeypad.svelte` — Physical `1–9`, `0`, `CLR` keypad with press-down animation
- `frontend/src/lib/components/AuthTerminal.svelte` — Split-chassis Login / Register view (`01_Auth_Terminal`)
- `frontend/src/lib/components/GameArena.svelte` — Active game deck, phosphor readout, range bar, attempt tape (`02_Game_Arena_Active` + `03_Game_Won_State`)
- `frontend/src/lib/components/LeaderboardTable.svelte` — Full Top 10 scoreboard (`04_Leaderboard_Full`)
- `frontend/src/routes/+page.svelte` — Main orchestrator switching Auth / Arena / Leaderboard views

---

### Task 1: Commit Approved FigCraft Design Artifact

**Files:**
- Commit: `design/guess-the-number-ui.figcraft`

- [ ] **Step 1: Stage and commit FigCraft file on `design/frontend-ui`**

```powershell
git add design/guess-the-number-ui.figcraft
git commit -m "design: add Neo-Brutalist UI design in FigCraft"
```

Expected: Clean commit on branch `design/frontend-ui`.

---

### Task 2: Initialize `shadcn-svelte`, Animation & Icon Dependencies

**Files:**
- Modify: `frontend/package.json`
- Modify: `frontend/src/routes/layout.css`
- Create: `frontend/components.json`
- Create: `frontend/src/lib/utils.ts`

- [ ] **Step 1: Install `shadcn-svelte` dependencies, `@lucide/svelte`, and `canvas-confetti`**

Run in `frontend/`:
```powershell
cd frontend
npm install -D tailwind-variants cn tw-animate-css @lucide/svelte @types/canvas-confetti
npm install canvas-confetti
```

- [ ] **Step 2: Initialize `shadcn-svelte` and add base components**

Run in `frontend/`:
```powershell
npx shadcn-svelte@latest init
npx shadcn-svelte@latest add button input card tabs badge
```
Select: Base color `Neutral`, CSS path `src/routes/layout.css`, alias `$lib`.

- [ ] **Step 3: Verify `npm run check` passes**

Run: `npm run check`
Expected: `0 errors and 0 warnings`.

- [ ] **Step 4: Commit**

```powershell
git add frontend/
git commit -m "chore(frontend): initialize shadcn-svelte, lucide icons, and confetti"
```

---

### Task 3: Apply Neo-Brutalist Theme Tokens & Override `shadcn-svelte` Components

**Files:**
- Modify: `frontend/src/routes/layout.css`
- Modify: `frontend/src/lib/components/ui/button/button.svelte`
- Modify: `frontend/src/lib/components/ui/card/card.svelte`
- Modify: `frontend/src/lib/components/ui/input/input.svelte`
- Modify: `frontend/src/lib/components/ui/tabs/tabs-list.svelte`
- Modify: `frontend/src/lib/components/ui/tabs/tabs-trigger.svelte`
- Modify: `frontend/src/lib/components/ui/badge/badge.svelte`

- [ ] **Step 1: Replace `:root` tokens in `frontend/src/routes/layout.css` with Neo-Brutalist palette**

```css
@import "tailwindcss";
@import "tw-animate-css";

:root {
  --radius: 4px;
  --background: #FAF7F0;
  --foreground: #111110;
  --card: #FAF7F0;
  --card-foreground: #111110;
  --popover: #FAF7F0;
  --popover-foreground: #111110;
  --primary: #FF4500;
  --primary-foreground: #111110;
  --secondary: #E2DFD5;
  --secondary-foreground: #111110;
  --muted: #E2DFD5;
  --muted-foreground: #555550;
  --accent: #FF4500;
  --accent-foreground: #111110;
  --destructive: #EF4444;
  --destructive-foreground: #FAF7F0;
  --border: #111110;
  --input: #111110;
  --ring: #111110;
}

@layer base {
  * {
    border-color: var(--border);
  }
  body {
    background-color: var(--background);
    color: var(--foreground);
    font-family: ui-monospace, SFMono-Regular, Menlo, Monaco, Consolas, monospace;
  }
}

@keyframes nb-shake {
  0%, 100% { transform: translateX(0); }
  20% { transform: translateX(-6px); }
  40% { transform: translateX(6px); }
  60% { transform: translateX(-4px); }
  80% { transform: translateX(4px); }
}

.animate-nb-shake {
  animation: nb-shake 0.35s ease-in-out;
}
```

- [ ] **Step 2: Customize `button.svelte`, `card.svelte`, `input.svelte`, `tabs-trigger.svelte`, `badge.svelte`**
  - `Button`: `border-2 border-[#111110] rounded-[4px] font-bold uppercase tracking-wider shadow-[4px_4px_0_#111110] transition-transform duration-75 active:translate-x-[3px] active:translate-y-[3px] active:shadow-none`
  - `Card`: `border-2 border-[#111110] rounded-[4px] shadow-[6px_6px_0_#111110] bg-[#FAF7F0]`
  - `Input`: `border-2 border-[#111110] rounded-[4px] bg-white font-mono focus-visible:ring-0 focus-visible:shadow-[3px_3px_0_#FF4500]`
  - `TabsTrigger`: active state `data-[state=active]:bg-[#111110] data-[state=active]:text-[#FAF7F0]`

- [ ] **Step 3: Verify build**

Run: `cd frontend; npm run build`
Expected: Vite build succeeds with zero errors.

- [ ] **Step 4: Commit**

```powershell
git add frontend/src/
git commit -m "style(frontend): apply Neo-Brutalist theme to layout and shadcn-svelte UI"
```

---

### Task 4: API Types, Client & Pure Range Helper (TDD)

**Files:**
- Create: `frontend/src/lib/types/api.ts`
- Create: `frontend/src/lib/api/client.ts`
- Create: `frontend/src/lib/utils/game-range.ts`
- Test: `frontend/src/lib/utils/game-range.test.ts`

- [ ] **Step 1: Add Vitest for unit tests**

Run: `cd frontend; npm install -D vitest`
Add `"test": "vitest run"` to `frontend/package.json` scripts.

- [ ] **Step 2: Write failing test for `computeSearchWindow`** in `frontend/src/lib/utils/game-range.test.ts`

```ts
import { describe, it, expect } from 'vitest';
import { computeSearchWindow } from './game-range';

describe('computeSearchWindow', () => {
	it('returns full 1..100 window when no guesses exist', () => {
		expect(computeSearchWindow(1, 100, [])).toEqual({
			low: 1,
			high: 100,
			candidates: 100
		});
	});

	it('narrows window from low and high hints', () => {
		const window = computeSearchWindow(1, 100, [
			{ guess: 25, hint: 'low' },
			{ guess: 42, hint: 'low' },
			{ guess: 64, hint: 'high' }
		]);
		expect(window).toEqual({ low: 43, high: 63, candidates: 21 });
	});
});
```

- [ ] **Step 3: Run test to verify it fails**

Run: `cd frontend; npm test`
Expected: FAIL (`Cannot find module './game-range'`).

- [ ] **Step 4: Implement `game-range.ts`, `api.ts`, and `client.ts`**

`frontend/src/lib/utils/game-range.ts`:
```ts
export type GuessHint = 'low' | 'high' | 'win';

export interface GuessEntry {
	guess: number;
	hint: GuessHint;
}

export function computeSearchWindow(min: number, max: number, history: GuessEntry[]) {
	let low = min;
	let high = max;
	for (const item of history) {
		if (item.hint === 'low') low = Math.max(low, item.guess + 1);
		if (item.hint === 'high') high = Math.min(high, item.guess - 1);
	}
	return { low, high, candidates: Math.max(0, high - low + 1) };
}
```

- [ ] **Step 5: Run test to verify it passes**

Run: `cd frontend; npm test`
Expected: PASS (2 tests).

- [ ] **Step 6: Commit**

```powershell
git add frontend/
git commit -m "feat(frontend): add API client, DTO types, and tested search window helper"
```

---

### Task 5: Tactile Components (`HeartLives` & `TactileKeypad`)

**Files:**
- Create: `frontend/src/lib/components/HeartLives.svelte`
- Create: `frontend/src/lib/components/TactileKeypad.svelte`

- [ ] **Step 1: Build `HeartLives.svelte`**
  - Renders `maxAttempts` (10) `Heart` icons from `@lucide/svelte`.
  - Active hearts filled `#EF4444` with `stroke="#111110"`, lost hearts `#D6D3C9`.
  - Last 1–2 hearts get `animate-pulse` for playful urgency; lost heart animates out with Svelte `scale`.

- [ ] **Step 2: Build `TactileKeypad.svelte`**
  - Uses `shadcn-svelte` `Button` (`variant="secondary"`) for `1–9`, `0`, `CLR` with press-down shadow effect.

- [ ] **Step 3: Run `npm run check`**
  Expected: `0 errors`.

- [ ] **Step 4: Commit**

```powershell
git add frontend/src/lib/components/
git commit -m "feat(frontend): add HeartLives and TactileKeypad components"
```

---

### Task 6: Screens (`AuthTerminal`, `GameArena`, `LeaderboardTable`) & `+page.svelte` Wiring

**Files:**
- Create: `frontend/src/lib/components/AuthTerminal.svelte`
- Create: `frontend/src/lib/components/GameArena.svelte`
- Create: `frontend/src/lib/components/LeaderboardTable.svelte`
- Modify: `frontend/src/routes/+page.svelte`

- [ ] **Step 1: Build `AuthTerminal.svelte`**
  - Split-chassis layout matching `01_Auth_Terminal` (`TEBAK ANGKANYA!`, Top 3 live leaderboard from `GET /api/v1/game/leaderboard?limit=3`, `shadcn-svelte` `Tabs` for `MASUK` / `DAFTAR AKUN`, `Input`, `Button` `MULAI MAIN ->`).

- [ ] **Step 2: Build `GameArena.svelte`**
  - Integrates `HeartLives`, phosphor readout (`064` + hint banner with `animate-nb-shake` on wrong guess), `computeSearchWindow` progress bar, `TactileKeypad`, attempt log, mini leaderboard, and victory state (`#052E16` phosphor green + `canvas-confetti` burst!).

- [ ] **Step 3: Build `LeaderboardTable.svelte`**
  - Full Top 10 scoreboard matching `04_Leaderboard_Full` with `[ <- BALIK KE GAME ]`.

- [ ] **Step 4: Wire `+page.svelte` and verify `npm run check && npm run build && npm test`**
  Expected: All checks and build pass.

- [ ] **Step 5: Commit**

```powershell
git add frontend/src/
git commit -m "feat(frontend): implement Neo-Brutalist Auth, GameArena, and Leaderboard screens"
```

