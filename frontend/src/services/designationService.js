import api from "./api";

// Get all designations
export const getAllDesignations = async () => {
    const response = await api.get("/Designation");
    return response.data;
};

// Get designation by ID
export const getDesignationById = async (id) => {
    const response = await api.get(`/Designation/${id}`);
    return response.data;
};

// Create designation
export const createDesignation = async (designationData) => {
    const response = await api.post("/Designation", designationData);
    return response.data;
};

// Update designation
export const updateDesignation = async (id, designationData) => {
    const response = await api.put(`/Designation/${id}`, designationData);
    return response.data;
};

// Delete designation
export const deleteDesignation = async (id) => {
    const response = await api.delete(`/Designation/${id}`);
    return response.data;
};