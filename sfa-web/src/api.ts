import type { Session } from './types';

const KEY = 'sfa_session';

// Read the saved login, if there is one
export function getSession(): Session | null {
  const text = localStorage.getItem(KEY);
  return text ? JSON.parse(text) : null;
}

export function saveSession(session: Session) {
  localStorage.setItem(KEY, JSON.stringify(session));
}

export function clearSession() {
  localStorage.removeItem(KEY);
}

// Send the email and password to the API
export async function login(email: string, password: string): Promise<Session> {
  const response = await fetch('/api/auth/login', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ email, password }),
  });

  if (response.status === 401) throw new Error('Email or password is incorrect.');
  if (!response.ok) throw new Error('Something went wrong. Is the API running?');

  return response.json();
}