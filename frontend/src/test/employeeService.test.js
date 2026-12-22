import { describe, expect, it, vi, beforeEach } from 'vitest';
import api from '../services/api';
import {
  getAllEmployees, getEmployeeById, createEmployee, updateEmployee,
  deleteEmployee, searchEmployees, uploadEmployeePhoto, getEmployeeHistory
} from '../services/employeeService';

vi.mock('../services/api', () => ({
  default: { get: vi.fn(), post: vi.fn(), put: vi.fn(), delete: vi.fn() }
}));

describe('employeeService', () => {
  beforeEach(() => vi.clearAllMocks());

  it('gets all employees', async () => {
    api.get.mockResolvedValue({ data: [{ employeeId: 1 }] });
    await expect(getAllEmployees()).resolves.toEqual([{ employeeId: 1 }]);
    expect(api.get).toHaveBeenCalledWith('/Employee');
  });

  it('gets an employee by ID', async () => {
    api.get.mockResolvedValue({ data: { employeeId: 4 } });
    await getEmployeeById(4);
    expect(api.get).toHaveBeenCalledWith('/Employee/4');
  });

  it('creates an employee with the supplied data', async () => {
    const dto = { firstName: 'Sara', email: 'sara@test.com' };
    api.post.mockResolvedValue({ data: { employeeId: 5 } });
    await createEmployee(dto);
    expect(api.post).toHaveBeenCalledWith('/Employee', dto);
  });

  it('updates an employee with the supplied ID and data', async () => {
    const dto = { firstName: 'Sara Updated' };
    api.put.mockResolvedValue({ data: dto });
    await updateEmployee(5, dto);
    expect(api.put).toHaveBeenCalledWith('/Employee/5', dto);
  });

  it('deletes an employee by ID', async () => {
    api.delete.mockResolvedValue({ data: { message: 'deleted' } });
    await deleteEmployee(5);
    expect(api.delete).toHaveBeenCalledWith('/Employee/5');
  });

  it('searches employees with query parameters', async () => {
    const params = { searchTerm: 'Sara', pageNumber: 2, pageSize: 5 };
    api.get.mockResolvedValue({ data: { data: [], totalRecords: 0 } });
    await searchEmployees(params);
    expect(api.get).toHaveBeenCalledWith('/Employee/search', { params });
  });

  it('uploads an employee photo as FormData', async () => {
    api.post.mockResolvedValue({ data: { profilePhotoPath: '/uploads/a.png' } });
    const file = new File(['image'], 'photo.png', { type: 'image/png' });
    await uploadEmployeePhoto(5, file);
    const [url, formData, config] = api.post.mock.calls[0];
    expect(url).toBe('/Employee/5/upload-photo');
    expect(formData).toBeInstanceOf(FormData);
    expect(formData.get('file')).toBe(file);
    expect(config.headers['Content-Type']).toBeUndefined();
  });

  it('gets employee history', async () => {
    api.get.mockResolvedValue({ data: [{ action: 'Employee Created' }] });
    await getEmployeeHistory(5);
    expect(api.get).toHaveBeenCalledWith('/Employee/5/history');
  });
});
