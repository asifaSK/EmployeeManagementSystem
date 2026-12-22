import { beforeEach, describe, expect, it } from 'vitest';
import { getCurrentUser, isAdmin, isAuthenticated } from '../services/authService';

describe('authService', () => {
  beforeEach(() => localStorage.clear());

  it('returns null when no user is stored', () => {
    expect(getCurrentUser()).toBeNull();
  });

  it('returns the parsed user from localStorage', () => {
    const user = { userId: 1, fullName: 'Admin User', role: 'Admin' };
    localStorage.setItem('user', JSON.stringify(user));
    expect(getCurrentUser()).toEqual(user);
  });

  it('returns true for an Admin role', () => {
    localStorage.setItem('user', JSON.stringify({ role: 'Admin' }));
    expect(isAdmin()).toBe(true);
  });

  it('returns false for a normal User role', () => {
    localStorage.setItem('user', JSON.stringify({ role: 'User' }));
    expect(isAdmin()).toBe(false);
  });

  it('checks authentication using the token', () => {
    expect(isAuthenticated()).toBe(false);
    localStorage.setItem('token', 'sample-token');
    expect(isAuthenticated()).toBe(true);
  });
});
