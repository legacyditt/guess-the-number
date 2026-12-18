export type GuessHint = "low" | "high" | "win";

export interface GuessEntry {
  guess: number;
  hint: GuessHint;
}

export interface SearchWindow {
  low: number;
  high: number;
  candidates: number;
}

/**
 * Computes the remaining valid number window from previous guess hints.
 */
export function computeSearchWindow(
  min: number,
  max: number,
  history: GuessEntry[],
): SearchWindow {
  let low = min;
  let high = max;

  for (const item of history) {
    if (item.hint === "low") {
      low = Math.max(low, item.guess + 1);
    } else if (item.hint === "high") {
      high = Math.min(high, item.guess - 1);
    }
  }

  return {
    low,
    high,
    candidates: Math.max(0, high - low + 1),
  };
}
