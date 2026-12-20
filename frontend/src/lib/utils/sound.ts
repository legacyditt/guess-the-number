/**
 * Zero-asset Web Audio API synthesizer for Neo-Brutalist tactile game sound effects.
 */

const MUTE_STORAGE_KEY = 'gtn_sfx_muted';
let mutedCache: boolean | null = null;
let sharedCtx: AudioContext | null = null;

function getAudioContext(): AudioContext | null {
	if (typeof window === 'undefined') return null;
	const Ctx =
		window.AudioContext ??
		(window as unknown as { webkitAudioContext?: typeof AudioContext }).webkitAudioContext;
	if (!Ctx) return null;
	if (!sharedCtx) sharedCtx = new Ctx();
	if (sharedCtx.state === 'suspended') void sharedCtx.resume();
	return sharedCtx;
}

/**
 * Unlocks Web Audio on a direct user gesture before async API calls.
 */
export function unlockAudio(): void {
	if (isMuted()) return;
	getAudioContext();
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

function scheduleTone(
	ctx: AudioContext,
	freq: number,
	durationSec: number,
	type: OscillatorType,
	gainPeak: number,
	delaySec: number,
	endFreq?: number
): void {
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

function playTone(
	freq: number,
	durationSec: number,
	type: OscillatorType = 'triangle',
	gainPeak = 0.22,
	delaySec = 0,
	endFreq?: number
): void {
	if (isMuted()) return;
	const ctx = getAudioContext();
	if (!ctx) return;

	if (ctx.state === 'suspended') {
		void ctx.resume().then(() => {
			scheduleTone(ctx, freq, durationSec, type, gainPeak, delaySec, endFreq);
		});
		return;
	}

	scheduleTone(ctx, freq, durationSec, type, gainPeak, delaySec, endFreq);
}

/** Short mechanical click for keypad and button presses. */
export function playClick(): void {
	playTone(620, 0.045, 'triangle', 0.2);
}

/** Low thud played when a guess is wrong. */
export function playWrong(): void {
	playTone(160, 0.16, 'sawtooth', 0.22, 0, 80);
}

/** Ascending arpeggio chime played on win. */
export function playWin(): void {
	const notes = [523.25, 659.25, 783.99, 1046.5];
	notes.forEach((n, idx) => playTone(n, 0.16, 'triangle', 0.25, idx * 0.08));
}

/** Descending tone played on game over. */
export function playLost(): void {
	const notes = [392.0, 329.63, 261.63];
	notes.forEach((n, idx) => playTone(n, 0.2, 'sawtooth', 0.2, idx * 0.12));
}