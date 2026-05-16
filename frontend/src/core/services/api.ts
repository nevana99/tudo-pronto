import { environment } from '../config/environment';
import { sessionStore } from '../shared/sessionStore';

export async function api<T>(path: string, options: RequestInit = {}): Promise<T> {
  const headers = new Headers(options.headers);
  headers.set('Content-Type', 'application/json');

  if (sessionStore.session?.token) {
    headers.set('Authorization', `Bearer ${sessionStore.session.token}`);
  }

  const response = await fetch(`${environment.apiUrl}${path}`, { ...options, headers });
  if (!response.ok) {
    const payload = await response.json().catch(() => null);
    throw new Error(payload?.message ?? 'Nao foi possivel concluir a acao.');
  }

  return response.status === 204 ? undefined as T : await response.json() as T;
}
