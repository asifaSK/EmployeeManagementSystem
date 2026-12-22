import api from "./api";

// Employee: Check in
export const checkIn = async () => {
    const response = await api.post("/Attendance/check-in");
    return response.data;
};

// Employee: Check out
export const checkOut = async () => {
    const response = await api.post("/Attendance/check-out");
    return response.data;
};

// Employee: Get own attendance history
export const getMyAttendance = async () => {
    const response = await api.get("/Attendance/my");
    return response.data;
};

// Admin: Get all employee attendance
export const getAllAttendance = async (date) => {
    const response = await api.get("/Attendance", {
        params: date ? { date } : {}
    });

    return response.data;
};
