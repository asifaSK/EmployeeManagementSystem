import { describe, expect, it, vi, beforeEach } from 'vitest';
import api from '../services/api';
import { getAllDesignations, getDesignationById, createDesignation, updateDesignation, deleteDesignation } from '../services/designationService';

vi.mock('../services/api', () => ({ default: { get: vi.fn(), post: vi.fn(), put: vi.fn(), delete: vi.fn() } }));

describe('designationService', () => {
  beforeEach(() => vi.clearAllMocks());

  it('gets all designations', async () => {
    api.get.mockResolvedValue({ data: [{ designationId: 1 }] });
    await expect(getAllDesignations()).resolves.toEqual([{ designationId: 1 }]);
    expect(api.get).toHaveBeenCalledWith('/Designation');
  });

  it('gets one designation by ID', async () => {
    api.get.mockResolvedValue({ data: { designationId: 2 } });
    await getDesignationById(2);
    expect(api.get).toHaveBeenCalledWith('/Designation/2');
  });

  it('creates a designation', async () => {
    const dto = { designationName: 'Developer' };
    api.post.mockResolvedValue({ data: dto });
    await createDesignation(dto);
    expect(api.post).toHaveBeenCalledWith('/Designation', dto);
  });

  it('updates a designation', async () => {
    const dto = { designationName: 'Senior Developer' };
    api.put.mockResolvedValue({ data: dto });
    await updateDesignation(2, dto);
    expect(api.put).toHaveBeenCalledWith('/Designation/2', dto);
  });

  it('deletes a designation', async () => {
    api.delete.mockResolvedValue({ data: true });
    await deleteDesignation(2);
    expect(api.delete).toHaveBeenCalledWith('/Designation/2');
  });
});
