import { apiClient } from './apiClient';
import type { AuthResponse, CreateUserRequest, User } from '@/types/auth';

export const authService = {
  login: (userName: string, password: string) =>
    apiClient.post<AuthResponse>('/auth/login', { userName, password }).then((r) => r.data),

  me: () => apiClient.get<User>('/auth/me').then((r) => r.data),

  getUsers: () => apiClient.get<User[]>('/users').then((r) => r.data),

  createUser: (request: CreateUserRequest) => apiClient.post<User>('/users', request).then((r) => r.data),

  deleteUser: (id: string) => apiClient.delete(`/users/${id}`),
};
