export interface LoginRequest {
  username: string;
  password: string;
}

export interface LoginResponse {
  username: string;
  role: string;
}

export interface AuthSession {
  username: string;
  role: string;
}

export interface MeResponse {
  username: string;
  role: string;
}
