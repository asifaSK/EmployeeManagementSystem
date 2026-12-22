import { describe, expect, it, vi, beforeEach } from 'vitest';
import api from '../services/api';
import { getAllDepartments, getDepartmentById, createDepartment, updateDepartment, deleteDepartment } from '../services/departmentService';

vi.mock('../services/api', () => ({ default: { get: vi.fn(), post: vi.fn(), put: vi.fn(), delete: vi.fn() } }));

describe('departmentService', () => {
  beforeEach(() => vi.clearAllMocks());

  it('gets all departments', async () => {
    api.get.mockResolvedValue({ data: [{ departmentId: 1 }] });
    await expect(getAllDepartments()).resolves.toEqual([{ departmentId: 1 }]);
    expect(api.get).toHaveBeenCalledWith('/Department');
  });

  it('gets one department by ID', async () => {
    api.get.mockResolvedValue({ data: { departmentId: 2 } });
    await getDepartmentById(2);
    expect(api.get).toHaveBeenCalledWith('/Department/2');
  });

  it('creates a department', async () => {
    const dto = { departmentName: 'HR', description: 'People team' };
    api.post.mockResolvedValue({ data: dto });
    await createDepartment(dto);
    expect(api.post).toHaveBeenCalledWith('/Department', dto);
  });

  it('updates a department', async () => {
    const dto = { departmentName: 'Human Resources' };
    api.put.mockResolvedValue({ data: dto });
    await updateDepartment(2, dto);
    expect(api.put).toHaveBeenCalledWith('/Department/2', dto);
  });

  it('deletes a department', async () => {
    api.delete.mockResolvedValue({ data: true });
    await deleteDepartment(2);
    expect(api.delete).toHaveBeenCalledWith('/Department/2');
  });
});
