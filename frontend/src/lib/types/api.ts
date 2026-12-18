export interface ApiResponse<T> {
	success: boolean;
	message: string;
	data: T | null;
	errors?: Record<string, string[]> | null;
}

export interface AuthPayload {
	username: string;
	password: string;
}

export interface AuthResponse {
	token: string;
	username: string;
	role: string;
	expiresAt: string;
}

export interface GameState {
	gameId: string;
	status: 'InProgress' | 'Won' | 'Lost' | string;
	message: string;
	attemptsLeft: number;
	min: number;
	max: number;
	usedAttempts: number | null;
	secretNumber: number | null;
}

export interface LeaderboardEntry {
	username: string;
	usedAttempts: number;
	finishedAt: string;
}