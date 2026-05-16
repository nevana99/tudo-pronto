import type { AuthResponse } from '../models/auth';
import { api } from './api';

export const authService = {
  register(payload: { name: string; userName: string; password: string; secretQuestion: string; secretAnswer: string }) {
    return api<AuthResponse>('/auth/register', { method: 'POST', body: JSON.stringify(payload) });
  },
  login(payload: { userName: string; password: string }) {
    return api<AuthResponse>('/auth/login', { method: 'POST', body: JSON.stringify(payload) });
  },
  recover(payload: { userName: string; secretQuestion: string; secretAnswer: string; newPassword: string }) {
    return api<boolean>('/auth/recover', { method: 'POST', body: JSON.stringify(payload) });
  }
};
