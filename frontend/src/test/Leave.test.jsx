import { describe, expect, it, vi, beforeEach } from 'vitest';
import { render, screen, fireEvent, waitFor } from '@testing-library/react';
import Leave from '../pages/Leave/Leave';
import { createLeaveRequest, getMyLeaveRequests } from '../services/leaveService';

vi.mock('../services/leaveService', () => ({
  createLeaveRequest: vi.fn(),
  getMyLeaveRequests: vi.fn()
}));

describe('My Leave page', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    getMyLeaveRequests.mockResolvedValue([]);
  });

  it('renders the leave application form and history', async () => {
    render(<Leave />);
    expect(screen.getByRole('heading', { name: 'My Leave' })).toBeInTheDocument();
    expect(screen.getByLabelText('Start Date')).toBeInTheDocument();
    expect(screen.getByLabelText('End Date')).toBeInTheDocument();
    expect(screen.getByLabelText('Reason')).toBeInTheDocument();
    expect(await screen.findByText('No leave requests found.')).toBeInTheDocument();
  });

  it('prevents selecting an end date earlier than the start date', () => {
    render(<Leave />);

    fireEvent.change(screen.getByLabelText('Start Date'), {
      target: { value: '2027-01-10' }
    });

    const endDateInput = screen.getByLabelText('End Date');

    fireEvent.change(endDateInput, {
      target: { value: '2027-01-09' }
    });

    expect(endDateInput.validity.rangeUnderflow).toBe(true);
    expect(createLeaveRequest).not.toHaveBeenCalled();
  });

  it('rejects a whitespace-only reason', async () => {
    render(<Leave />);
    fireEvent.change(screen.getByLabelText('Start Date'), { target: { value: '2027-01-10' } });
    fireEvent.change(screen.getByLabelText('End Date'), { target: { value: '2027-01-11' } });
    fireEvent.change(screen.getByLabelText('Reason'), { target: { value: '   ' } });
    fireEvent.click(screen.getByRole('button', { name: 'Submit Request' }));
    expect(await screen.findByText('Please enter a reason for leave.')).toBeInTheDocument();
    expect(createLeaveRequest).not.toHaveBeenCalled();
  });

  it('submits valid leave data and refreshes history', async () => {
    createLeaveRequest.mockResolvedValue({ leaveRequestId: 1 });
    render(<Leave />);
    fireEvent.change(screen.getByLabelText('Start Date'), { target: { value: '2027-01-10' } });
    fireEvent.change(screen.getByLabelText('End Date'), { target: { value: '2027-01-11' } });
    fireEvent.change(screen.getByLabelText('Reason'), { target: { value: '  Personal work  ' } });
    fireEvent.click(screen.getByRole('button', { name: 'Submit Request' }));
    expect(await screen.findByText('Leave request submitted successfully.')).toBeInTheDocument();
    expect(createLeaveRequest).toHaveBeenCalledWith({ startDate: '2027-01-10', endDate: '2027-01-11', reason: 'Personal work' });
    await waitFor(() => expect(getMyLeaveRequests).toHaveBeenCalledTimes(2));
  });
});
