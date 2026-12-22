import { describe, expect, it, beforeEach, vi } from 'vitest';
import { render, screen } from '@testing-library/react';
import { MemoryRouter, Routes, Route } from 'react-router-dom';
import ProtectedRoute from '../components/ProtectedRoute/ProtectedRoute';
import AdminRoute from '../components/AdminRoute/AdminRoute';

vi.mock('../services/authService', () => ({ isAdmin: vi.fn() }));
import { isAdmin } from '../services/authService';

describe('route guards', () => {
  beforeEach(() => {
    localStorage.clear();
    vi.clearAllMocks();
  });

  it('redirects an unauthenticated visitor to login', () => {
    render(<MemoryRouter initialEntries={['/private']}><Routes>
      <Route path="/login" element={<h1>Login page</h1>} />
      <Route element={<ProtectedRoute />}><Route path="/private" element={<h1>Private page</h1>} /></Route>
    </Routes></MemoryRouter>);
    expect(screen.getByRole('heading', { name: 'Login page' })).toBeInTheDocument();
  });

  it('renders a protected page when a token exists', () => {
    localStorage.setItem('token', 'test-token');
    render(<MemoryRouter initialEntries={['/private']}><Routes>
      <Route path="/login" element={<h1>Login page</h1>} />
      <Route element={<ProtectedRoute />}><Route path="/private" element={<h1>Private page</h1>} /></Route>
    </Routes></MemoryRouter>);
    expect(screen.getByRole('heading', { name: 'Private page' })).toBeInTheDocument();
  });

  it('redirects a non-admin to employees', () => {
    isAdmin.mockReturnValue(false);
    render(<MemoryRouter initialEntries={['/admin']}><Routes>
      <Route path="/employees" element={<h1>Employees page</h1>} />
      <Route element={<AdminRoute />}><Route path="/admin" element={<h1>Admin page</h1>} /></Route>
    </Routes></MemoryRouter>);
    expect(screen.getByRole('heading', { name: 'Employees page' })).toBeInTheDocument();
  });

  it('renders an admin-only page for an admin', () => {
    isAdmin.mockReturnValue(true);
    render(<MemoryRouter initialEntries={['/admin']}><Routes>
      <Route path="/employees" element={<h1>Employees page</h1>} />
      <Route element={<AdminRoute />}><Route path="/admin" element={<h1>Admin page</h1>} /></Route>
    </Routes></MemoryRouter>);
    expect(screen.getByRole('heading', { name: 'Admin page' })).toBeInTheDocument();
  });
});
