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