import { beforeEach, describe, expect, it, vi } from "vitest";
import { fireEvent, render, screen } from "@testing-library/react";
import { MemoryRouter } from "react-router-dom";

import Employees from "../pages/Employees/Employees";
import Departments from "../pages/Departments/Departments";
import Designations from "../pages/Designations/Designations";
import Attendance from "../pages/Attendance/Attendance";
import AdminAttendance from "../pages/Attendance/AdminAttendance";
import EmployeeHistory from "../pages/EmployeeHistory/EmployeeHistory";

import { isAdmin } from "../services/authService";
import {
    searchEmployees,
    getAllEmployees,
    getEmployeeHistory
} from "../services/employeeService";
import { getAllDepartments } from "../services/departmentService";
import { getAllDesignations } from "../services/designationService";
import {
    getMyAttendance,
    getAllAttendance
} from "../services/attendanceService";

vi.mock("../services/authService", () => ({
    isAdmin: vi.fn()
}));

vi.mock("../services/employeeService", () => ({
    searchEmployees: vi.fn(),
    getAllEmployees: vi.fn(),
    getEmployeeHistory: vi.fn(),
    deleteEmployee: vi.fn(),
    exportEmployeesToExcel: vi.fn(),
    exportEmployeesToPdf: vi.fn()
}));

vi.mock("../services/departmentService", () => ({
    getAllDepartments: vi.fn(),
    createDepartment: vi.fn(),
    updateDepartment: vi.fn(),
    deleteDepartment: vi.fn()
}));

vi.mock("../services/designationService", () => ({
    getAllDesignations: vi.fn(),
    createDesignation: vi.fn(),
    updateDesignation: vi.fn(),
    deleteDesignation: vi.fn()
}));

vi.mock("../services/attendanceService", () => ({
    getMyAttendance: vi.fn(),
    getAllAttendance: vi.fn(),
    checkIn: vi.fn(),
    checkOut: vi.fn()
}));

const employee = {
    employeeId: 7,
    firstName: "Riya",
    lastName: "Sharma",
    fullName: "Riya Sharma",
    email: "riya@example.com",
    phone: "9876543210",
    joiningDate: "2025-01-01",
    salary: 50000,
    departmentId: 1,
    departmentName: "Engineering",
    designationId: 1,
    designationName: "Developer",
    isActive: true
};

const department = {
    departmentId: 1,
    departmentName: "Engineering",
    description: "Software team"
};

const designation = {
    designationId: 1,
    designationName: "Developer"
};

beforeEach(() => {
    vi.clearAllMocks();
    isAdmin.mockReturnValue(true);
    getAllDepartments.mockResolvedValue([department]);
    getAllDesignations.mockResolvedValue([designation]);
    getAllEmployees.mockResolvedValue([employee]);
    searchEmployees.mockResolvedValue({
        data: [employee],
        totalPages: 1,
        totalRecords: 1
    });
    getMyAttendance.mockResolvedValue([]);
    getAllAttendance.mockResolvedValue([]);
    getEmployeeHistory.mockResolvedValue([]);
    window.confirm = vi.fn(() => true);
});

describe("Employee Management page", () => {
    it("loads employee records and shows admin actions", async () => {
        render(<MemoryRouter><Employees /></MemoryRouter>);

        expect(await screen.findByText("Riya Sharma")).toBeInTheDocument();
        expect(screen.getByRole("button", { name: /Add Employee/i })).toBeInTheDocument();
        expect(screen.getByRole("button", { name: /Export Excel/i })).toBeInTheDocument();
        expect(screen.getByRole("button", { name: /Export PDF/i })).toBeInTheDocument();
    });

    it("shows view-only actions for a normal user", async () => {
        isAdmin.mockReturnValue(false);
        render(<MemoryRouter><Employees /></MemoryRouter>);

        expect(await screen.findByText("Riya Sharma")).toBeInTheDocument();
        expect(screen.queryByRole("button", { name: /Add Employee/i })).not.toBeInTheDocument();
        expect(screen.queryByRole("button", { name: /Export Excel/i })).not.toBeInTheDocument();
    });
});

describe("Department Management page", () => {
    it("loads departments and opens the add form for admin", async () => {
        render(<Departments />);

        expect(await screen.findByText("Engineering")).toBeInTheDocument();
        fireEvent.click(screen.getByRole("button", { name: /Add Department/i }));
        expect(screen.getByText("Add New Department")).toBeInTheDocument();
        expect(screen.getByRole("button", { name: "Save Department" })).toBeInTheDocument();
    });

    it("hides add action for a normal user", async () => {
        isAdmin.mockReturnValue(false);
        render(<Departments />);

        expect(await screen.findByText("Engineering")).toBeInTheDocument();
        expect(screen.queryByRole("button", { name: /Add Department/i })).not.toBeInTheDocument();
        expect(screen.getByText("View Only")).toBeInTheDocument();
    });
});

describe("Designation Management page", () => {
    it("loads designations and opens the add form", async () => {
        render(<Designations />);

        expect(await screen.findByText("Developer")).toBeInTheDocument();
        fireEvent.click(screen.getByRole("button", { name: /Add Designation/i }));
        expect(screen.getByText("Add New Designation")).toBeInTheDocument();
        expect(screen.getByRole("button", { name: "Save Designation" })).toBeInTheDocument();
    });

    it("hides add action for a normal user", async () => {
        isAdmin.mockReturnValue(false);
        render(<Designations />);

        expect(await screen.findByText("Developer")).toBeInTheDocument();
        expect(screen.queryByRole("button", { name: /Add Designation/i })).not.toBeInTheDocument();
        expect(screen.getByText("View Only")).toBeInTheDocument();
    });
});

describe("Employee Attendance page", () => {
    it("loads attendance and enables check-in when no record exists today", async () => {
        render(<Attendance />);

        expect(await screen.findByText("Not Checked In")).toBeInTheDocument();
        expect(screen.getByRole("button", { name: /Check In/i })).toBeEnabled();
        expect(screen.getByRole("button", { name: /Check Out/i })).toBeDisabled();
    });
});

describe("Admin Attendance page", () => {
    it("loads attendance summary and date filter", async () => {
        render(<AdminAttendance />);

        expect(await screen.findByText("Attendance Management")).toBeInTheDocument();
        expect(screen.getByText("Total Active Employees")).toBeInTheDocument();
        expect(screen.getByText("Attendance Records")).toBeInTheDocument();
        expect(getAllAttendance).toHaveBeenCalled();
    });
});

describe("Employee History page", () => {
    it("loads employees and retrieves history for the selected employee", async () => {
        getEmployeeHistory.mockResolvedValue([{
            historyId: 1,
            action: "Employee Created",
            oldValue: null,
            newValue: "Riya Sharma",
            changedBy: "Admin",
            changedAtUtc: "2026-12-20T10:00:00Z"
        }]);

        render(<EmployeeHistory />);

        const employeeSelect = await screen.findByRole("combobox");
        fireEvent.change(employeeSelect, { target: { value: "7" } });

        expect(await screen.findByText("Employee Created")).toBeInTheDocument();
        expect(getEmployeeHistory).toHaveBeenCalledWith("7");
    });
});
