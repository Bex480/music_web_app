export interface LoginRequest {
  username: string;
  password: string;
}

export interface RegisterRequest {
  username: string;
  password: string;
}

export interface RefreshTokenRequest {
  refreshToken: string;
}

export interface AuthResponse {
  userId: number;
  username: string;
  token: string;
  refreshToken: string;
}

export interface User {
  userId: number;
  username: string;
}
