export enum UserRole {
  User = 0,
  Admin = 1
}

export interface LoginRequestDto {
  email: string;
  password: string;
}

export interface LoginResponseDto {
  token: string;
  email: string;
  role: UserRole;
}

export interface RegisterRequestDto {
  email: string;
  password: string;
  confirmPassword: string;
}

export interface RegisterResponseDto {
  success: boolean;
  message: string;
  token: string | null;
}

export interface ApiErrorDto {
  message: string;
}
