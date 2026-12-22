
import api from "./api";

// Apply for leave
export const createLeaveRequest = async (leaveData) => {
    const response = await api.post("/Leave", leaveData);
    return response.data;
};

// Get logged-in employee's leave requests
export const getMyLeaveRequests = async () => {
    const response = await api.get("/Leave/my");
    return response.data;
};

// Admin: Get all leave requests
export const getAllLeaveRequests = async () => {
    const response = await api.get("/Leave");
    return response.data;
};

// Admin: Approve or reject a leave request
export const updateLeaveStatus = async (id, statusData) => {
    const response = await api.put(`/Leave/${id}/status`, statusData);
    return response.data;
};
