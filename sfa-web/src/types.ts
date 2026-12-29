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

export const STAGES = ['New', 'Contacted', 'Qualified', 'Proposal', 'Won', 'Lost'] as const;
export type Stage = (typeof STAGES)[number];

export interface Lead {
  id: number;
  company: string;
  contactName: string;
  email: string | null;
  value: number;
  stage: Stage;
  ownerId: number | null;
  territoryId: number | null;
}

export interface NewLead {
  company: string;
  contactName: string;
  email: string | null;
  value: number;
}

export interface Summary {
  openLeads: number;
  pipelineValue: number;
  wonValue: number;
  winRate: number;
  stages: { stage: Stage; count: number }[];
  reps: { name: string; leads: number; won: number; wonValue: number }[];
}

export interface Rep {
  id: number;
  name: string;
}

export const ROLES: Role[] = ['Rep', 'Manager', 'Admin'];

export interface Territory {
  id: number;
  name: string;
}

export interface UserDetails {
  id: number;
  name: string;
  email: string;
  role: Role;
  territoryId: number | null;
}

export interface NewUser {
  name: string;
  email: string;
  password: string;
  role: Role;
}