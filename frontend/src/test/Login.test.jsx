import { describe, expect, it, vi, beforeEach } from 'vitest';
import { render, screen, fireEvent } from '@testing-library/react';
import { MemoryRouter, Routes, Route } from 'react-router-dom';
import Login from '../auth/Login';
import api from '../services/api';

vi.mock('../services/api', () => ({ default: { post: vi.fn() } }));

function renderLogin() {
  return render(<MemoryRouter initialEntries={['/login']}><Routes>
    <Route path="/login" element={<Login />} />
    <Route path="/" element={<h1>Dashboard page</h1>} />
  </Routes></MemoryRouter>);
}

describe('Login page', () => {
  beforeEach(() => { localStorage.clear(); vi.clearAllMocks(); });

  it('renders email, password and login controls', () => {
    renderLogin();
    expect(screen.getByLabelText('Email')).toBeInTheDocument();
    expect(screen.getByLabelText('Password')).toBeInTheDocument();
    expect(screen.getByRole('button', { name: 'Login' })).toBeInTheDocument();
  });

  it('submits credentials and stores token and user', async () => {
    api.post.mockResolvedValue({ data: { token: 'jwt-token', userId: 7, fullName: 'Sara', email: 'sara@test.com', role: 'User' } });
    renderLogin();
    fireEvent.change(screen.getByLabelText('Email'), { target: { value: 'sara@test.com' } });
    fireEvent.change(screen.getByLabelText('Password'), { target: { value: 'Secret123!' } });
    fireEvent.click(screen.getByRole('button', { name: 'Login' }));
    await screen.findByRole('heading', { name: 'Dashboard page' });
    expect(api.post).toHaveBeenCalledWith('/auth/login', { email: 'sara@test.com', password: 'Secret123!' });
    expect(localStorage.getItem('token')).toBe('jwt-token');
    expect(JSON.parse(localStorage.getItem('user'))).toEqual({ userId: 7, fullName: 'Sara', email: 'sara@test.com', role: 'User' });
  });

  it('shows the API error message when login fails', async () => {
    api.post.mockRejectedValue({ response: { data: { message: 'Invalid credentials' } } });
    renderLogin();
    fireEvent.change(screen.getByLabelText('Email'), { target: { value: 'bad@test.com' } });
    fireEvent.change(screen.getByLabelText('Password'), { target: { value: 'wrong' } });
    fireEvent.click(screen.getByRole('button', { name: 'Login' }));
    expect(await screen.findByText('Invalid credentials')).toBeInTheDocument();
  });

  it('shows the fallback error when the API has no message', async () => {
    api.post.mockRejectedValue(new Error('Network error'));
    renderLogin();
    fireEvent.change(screen.getByLabelText('Email'), { target: { value: 'bad@test.com' } });
    fireEvent.change(screen.getByLabelText('Password'), { target: { value: 'wrong' } });
    fireEvent.click(screen.getByRole('button', { name: 'Login' }));
    expect(await screen.findByText('Invalid email or password.')).toBeInTheDocument();
  });
});
