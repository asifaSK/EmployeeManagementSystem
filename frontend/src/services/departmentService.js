import api from "./api";

// Get all departments
export const getAllDepartments = async () => {
    const response = await api.get("/Department");
    return response.data;
};

// Get department by ID
export const getDepartmentById = async (id) => {
    const response = await api.get(`/Department/${id}`);
    return response.data;
};

// Create department
export const createDepartment = async (departmentData) => {
    const response = await api.post("/Department", departmentData);
    return response.data;
};

// Update department
export const updateDepartment = async (id, departmentData) => {
    const response = await api.put(`/Department/${id}`, departmentData);
    return response.data;
};

// Delete department
export const deleteDepartment = async (id) => {
    const response = await api.delete(`/Department/${id}`);
    return response.data;
};