import { describe, expect, it, vi, beforeEach } from 'vitest';
import { render, screen, fireEvent } from '@testing-library/react';
import AdminLeave from '../pages/Leave/AdminLeave';
import { getAllLeaveRequests, updateLeaveStatus } from '../services/leaveService';

vi.mock('../services/leaveService', () => ({
  getAllLeaveRequests: vi.fn(),
  updateLeaveStatus: vi.fn()
}));

describe('Admin Leave page', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    getAllLeaveRequests.mockResolvedValue([]);
  });

  it('shows the empty state when no requests exist', async () => {
    render(<AdminLeave />);
    expect(await screen.findByText('No leave requests found.')).toBeInTheDocument();
  });

  it('renders a pending request with approve and reject actions', async () => {
    getAllLeaveRequests.mockResolvedValue([{
      leaveRequestId: 12, employeeName: 'Sara Shaik', startDate: '2027-01-10',
      endDate: '2027-01-11', reason: 'Personal', status: 'Pending', adminComments: ''
    }]);
    render(<AdminLeave />);
    expect(await screen.findByText('Sara Shaik')).toBeInTheDocument();
    expect(screen.getByRole('button', { name: 'Approve' })).toBeInTheDocument();
    expect(screen.getByRole('button', { name: 'Reject' })).toBeInTheDocument();
  });

  it('approves a pending leave request and refreshes the list', async () => {
    getAllLeaveRequests.mockResolvedValue([{
      leaveRequestId: 12, employeeName: 'Sara Shaik', startDate: '2027-01-10',
      endDate: '2027-01-11', reason: 'Personal', status: 'Pending', adminComments: ''
    }]);
    updateLeaveStatus.mockResolvedValue({});
    render(<AdminLeave />);
    fireEvent.click(await screen.findByRole('button', { name: 'Approve' }));
    expect(await screen.findByText('Leave request approved successfully.')).toBeInTheDocument();
    expect(updateLeaveStatus).toHaveBeenCalledWith(12, { status: 'Approved', adminComments: '' });
  });
});
