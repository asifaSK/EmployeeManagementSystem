import { describe, expect, it, vi, beforeEach } from 'vitest';
import api from '../services/api';
import { checkIn, checkOut, getMyAttendance, getAllAttendance } from '../services/attendanceService';

vi.mock('../services/api', () => ({ default: { get: vi.fn(), post: vi.fn() } }));

describe('attendanceService', () => {
  beforeEach(() => vi.clearAllMocks());

  it('sends a check-in request', async () => {
    api.post.mockResolvedValue({ data: { attendanceId: 1 } });
    await checkIn();
    expect(api.post).toHaveBeenCalledWith('/Attendance/check-in');
  });

  it('sends a check-out request', async () => {
    api.post.mockResolvedValue({ data: { attendanceId: 1 } });
    await checkOut();
    expect(api.post).toHaveBeenCalledWith('/Attendance/check-out');
  });

  it('gets the current employee attendance history', async () => {
    api.get.mockResolvedValue({ data: [] });
    await getMyAttendance();
    expect(api.get).toHaveBeenCalledWith('/Attendance/my');
  });

  it('gets all attendance with a date filter', async () => {
    api.get.mockResolvedValue({ data: [] });
    await getAllAttendance('2026-12-21');
    expect(api.get).toHaveBeenCalledWith('/Attendance', { params: { date: '2026-12-21' } });
  });

  it('gets all attendance without a date filter', async () => {
    api.get.mockResolvedValue({ data: [] });
    await getAllAttendance();
    expect(api.get).toHaveBeenCalledWith('/Attendance', { params: {} });
  });
});
