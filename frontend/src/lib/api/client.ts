import type {
	ApiResponse,
	AuthPayload,
	AuthResponse,
	GameState,
	LeaderboardEntry
} from '#lib/types/api.ts';

const API_BASE_URL =
	(import.meta.env.VITE_API_BASE_URL as string | undefined) ?? 'http://localhost:5253';

/**
 * Typed HTTP error thrown when an API request fails or returns a non-success envelope.
 */
export class ApiError extends Error {
	status: number;
	errors?: Record<string, string[]> | null;

	constructor(message: string, status: number, errors?: Record<string, string[]> | null) {
		super(message);
		this.name = 'ApiError';
		this.status = status;
		this.errors = errors;
	}
}

/**
 * Executes an HTTP JSON request, attaching a Bearer token when provided and unwrapping {@link ApiResponse}.
 * @param path Relative API endpoint path.
 * @param options Optional Fetch API configuration.
 * @param token Optional JWT access token for protected endpoints.
 * @returns The unwrapped response payload.
 * @throws {ApiError} When the HTTP status is non-2xx or the API envelope reports failure.
 */
async function request<T>(
	path: string,
	options: RequestInit = {},
	token?: string | null
): Promise<T> {
	const headers = new Headers(options.headers);
	headers.set('Content-Type', 'application/json');
	if (token) {
		headers.set('Authorization', `Bearer ${token}`);
	}

	const response = await fetch(`${API_BASE_URL}${path}`, {
		...options,
		headers
	});

	let payload: ApiResponse<T> | null = null;
	try {
		payload = (await response.json()) as ApiResponse<T>;
	} catch {
		// Response body may be empty on 500 or network proxy errors
	}

	if (!response.ok || !payload?.success || payload.data === null) {
		const message = payload?.message || `Terjadi kesalahan server (${response.status}).`;
		throw new ApiError(message, response.status, payload?.errors);
	}

	return payload.data;
}

/**
 * Typed API client for GuessNumberApi v1 auth and game endpoints.
 */
export const api = {
	register(body: AuthPayload) {
		return request<AuthResponse>('/api/v1/auth/register', {
			method: 'POST',
			body: JSON.stringify(body)
		});
	},

	login(body: AuthPayload) {
		return request<AuthResponse>('/api/v1/auth/login', {
			method: 'POST',
			body: JSON.stringify(body)
		});
	},

	startGame(token: string) {
		return request<GameState>('/api/v1/game/start', { method: 'POST' }, token);
	},

	makeGuess(token: string, gameId: string, guess: number) {
		return request<GameState>(
			`/api/v1/game/${gameId}/guess`,
			{
				method: 'POST',
				body: JSON.stringify({ guess })
			},
			token
		);
	},

	getLeaderboard(limit = 10) {
		return request<LeaderboardEntry[]>(`/api/v1/game/leaderboard?limit=${limit}`);
	}
};