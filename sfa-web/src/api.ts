import type {
  Lead, NewLead, NewUser, Rep, Session, Summary, Territory, UserDetails,
} from './types';

const KEY = 'sfa_session'; //login is saved under key

// Read the saved login, if there is one
//localStorage can hold only text, so the session is converted each way
export function getSession(): Session | null {
  const text = localStorage.getItem(KEY);
  return text ? JSON.parse(text) : null;//means "if there is text, turn it into an object, otherwise return null".
}

export function saveSession(session: Session) {
  localStorage.setItem(KEY, JSON.stringify(session));//Turns the session into JSON text and saves it. You use this after logging in.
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

// Send a request with the user's token
async function request<T>(path: string, options: RequestInit = {}): Promise<T> {
  const response = await fetch(`/api${path}`, {
    ...options,
    headers: {
      'Content-Type': 'application/json',
      Authorization: `Bearer ${getSession()?.token}`,
    },
  });

  // The token is missing or has expired
  if (response.status === 401) {
    clearSession();
    window.location.reload();
  }
  if (!response.ok) {
    const body = await response.json().catch(() => null);
    throw new Error(typeof body === 'string' ? body : `Request failed (${response.status}).`);
  }

  // 204 means success with nothing to read
  if (response.status === 204) return undefined as T;

  return response.json();
}

export function getLeads() {
  return request<Lead[]>('/leads');
}

export function updateLead(lead: Lead) {
  return request<Lead>(`/leads/${lead.id}`, {
    method: 'PUT',
    body: JSON.stringify(lead),
  });
}

export function createLead(lead: NewLead) {
  return request<Lead>('/leads', {
    method: 'POST',
    body: JSON.stringify(lead),
  });
}

export function getSummary() {
  return request<Summary>('/reports/summary');
}

export function getReps() {
  return request<Rep[]>('/reps');
}

export function assignLead(leadId: number, ownerId: number) {
  return request<Lead>(`/leads/${leadId}/owner`, {
    method: 'PUT',
    body: JSON.stringify({ ownerId }),
  });
}


export function getUsers() {
  return request<UserDetails[]>('/users');
}

export function createUser(user: NewUser) {
  return request<UserDetails>('/users', { method: 'POST', body: JSON.stringify(user) });
}

export function setTerritory(userId: number, territoryId: number) {
  return request<void>(`/users/${userId}/territory`, {
    method: 'PUT',
    body: JSON.stringify({ territoryId }),
  });
}

export function getTerritories() {
  return request<Territory[]>('/territories');
}

export function createTerritory(name: string) {
  return request<Territory>('/territories', { method: 'POST', body: JSON.stringify({ name }) });
}