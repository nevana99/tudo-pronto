import { reactive } from 'vue';
import type { Session } from '../models/auth';

const storageKey = 'tudo-pronto-session';

export const sessionStore = reactive({
  session: loadSession(),
  set(session: Session) {
    this.session = session;
    localStorage.setItem(storageKey, JSON.stringify(session));
  },
  clear() {
    this.session = null;
    localStorage.removeItem(storageKey);
  }
});

function loadSession(): Session | null {
  const raw = localStorage.getItem(storageKey);
  return raw ? JSON.parse(raw) as Session : null;
}
