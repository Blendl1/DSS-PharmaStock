export type Role = 'Admin' | 'Pharmacist' | 'Employee';

export const ROLES: Role[] = ['Admin', 'Pharmacist', 'Employee'];

export interface User {
  id: string;
  userName: string;
  email: string;
  fullName: string;
  role: Role;
}

export interface AuthResponse {
  token: string;
  expiresAt: string;
  user: User;
}

export interface CreateUserRequest {
  userName: string;
  email: string;
  fullName: string;
  password: string;
  role: Role;
}
