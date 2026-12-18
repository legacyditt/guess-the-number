/**
 * Standard API response envelope returned by all backend v1 endpoints.
 * @template T Type of the response payload when the request succeeds.
 */
export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T | null;
  errors?: Record<string, string[]> | null;
}

/**
 * Credentials payload sent to login and registration endpoints.
 */
export interface AuthPayload {
  username: string;
  password: string;
}

/**
 * Authenticated player session metadata and signed JWT access token.
 */
export interface AuthResponse {
  token: string;
  username: string;
  role: string;
  expiresAt: string;
}

/**
 * Public game session state returned after starting a game or submitting a guess.
 */
export interface GameState {
  gameId: string;
  status: "playing" | "won" | "lost" | string;
  message: string;
  attemptsLeft: number;
  min: number;
  max: number;
  usedAttempts: number | null;
  /** Revealed only after the game finishes (Won or Lost) to prevent cheating. */
  secretNumber: number | null;
}

/**
 * Single winning entry displayed in the public leaderboard.
 */
export interface LeaderboardEntry {
  username: string;
  usedAttempts: number;
  finishedAt: string;
}
