import api from "./api";

//Get all employees
export const getAllEmployees = async () =>{
    const response = await api.get("/Employee");
    return response.data;
};

//Get Employee by ID
export const getEmployeeById = async (id)=>{
    const response = await api.get(`/Employee/${id}`);
    return response.data;
};

//Create Employee
export const createEmployee = async (employeeData) =>{
    const response = await api.post("/Employee",employeeData);
    return response.data;
};

//Update Employee
export const updateEmployee = async (id,employeeData) =>{
    const response = await api.put(`/Employee/${id}`,employeeData);
    return response.data;
};

//Delete Employee
export const deleteEmployee = async (id)=>{
    const response = await api.delete(`/Employee/${id}`);
    return response.data;
};

// Search, filter, sort and paginate employees
export const searchEmployees = async (params) => {
    const response = await api.get("/Employee/search", {
        params: params
    });

    return response.data;
};


 
// Upload employee profile photo
export const uploadEmployeePhoto = async (id, photoFile) => {

    const formData = new FormData();

    formData.append("file", photoFile);

    const response = await api.post(
        `/Employee/${id}/upload-photo`,
        formData,
        {
            headers: {
                "Content-Type": undefined
            }
        }
    );

    return response.data;
};

// Get employee history
export const getEmployeeHistory = async (id) => {
    const response = await api.get(`/Employee/${id}/history`);
    return response.data;
};

// Export employees to Excel
export const exportEmployeesToExcel = async () => {
    const response = await api.get("/Employee/export/excel", {
        responseType: "blob"
    });

    const url = window.URL.createObjectURL(
        new Blob([response.data])
    );

    const link = document.createElement("a");
    link.href = url;
    link.download = "Employees.xlsx";

    document.body.appendChild(link);
    link.click();

    link.remove();
    window.URL.revokeObjectURL(url);
};

// Export employees to PDF
export const exportEmployeesToPdf = async () => {
    const response = await api.get("/Employee/export/pdf", {
        responseType: "blob"
    });

    const url = window.URL.createObjectURL(response.data);

    const link = document.createElement("a");
    link.href = url;
    link.download = "Employees.pdf";

    document.body.appendChild(link);
    link.click();

    link.remove();
    window.URL.revokeObjectURL(url);
};