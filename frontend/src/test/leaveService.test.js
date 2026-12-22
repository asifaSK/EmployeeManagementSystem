import { describe, expect, it, vi, beforeEach } from 'vitest';
import api from '../services/api';
import { createLeaveRequest, getMyLeaveRequests, getAllLeaveRequests, updateLeaveStatus } from '../services/leaveService';

vi.mock('../services/api', () => ({ default: { get: vi.fn(), post: vi.fn(), put: vi.fn() } }));

describe('leaveService', () => {
  beforeEach(() => vi.clearAllMocks());

  it('creates a leave request', async () => {
    const dto = { startDate: '2027-01-01', endDate: '2027-01-02', reason: 'Personal' };
    api.post.mockResolvedValue({ data: { leaveRequestId: 1 } });
    await createLeaveRequest(dto);
    expect(api.post).toHaveBeenCalledWith('/Leave', dto);
  });

  it('gets the current employee leave requests', async () => {
    api.get.mockResolvedValue({ data: [] });
    await getMyLeaveRequests();
    expect(api.get).toHaveBeenCalledWith('/Leave/my');
  });

  it('gets all leave requests for admin', async () => {
    api.get.mockResolvedValue({ data: [] });
    await getAllLeaveRequests();
    expect(api.get).toHaveBeenCalledWith('/Leave');
  });

  it('updates a leave request status', async () => {
    const dto = { status: 'Approved', adminComments: 'Approved' };
    api.put.mockResolvedValue({ data: dto });
    await updateLeaveStatus(3, dto);
    expect(api.put).toHaveBeenCalledWith('/Leave/3/status', dto);
  });
});
