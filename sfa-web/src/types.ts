export type Role = 'Rep' | 'Manager' | 'Admin';

export interface User {
  id: number;
  name: string;
  role: Role;
}

export interface Session {
  token: string;
  user: User;
}