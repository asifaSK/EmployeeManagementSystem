
import { render, screen, fireEvent, waitFor } from "@testing-library/react";
import { describe, it, expect, vi, beforeEach, afterEach } from "vitest";
import Departments from "../pages/Departments/Departments";

import {
    getAllDepartments,
    createDepartment,
    updateDepartment,
    deleteDepartment
} from "../services/departmentService";

import { isAdmin } from "../services/authService";

vi.mock("../services/departmentService", () => ({
    getAllDepartments: vi.fn(),
    createDepartment: vi.fn(),
    updateDepartment: vi.fn(),
    deleteDepartment: vi.fn()
}));

vi.mock("../services/authService", () => ({
    isAdmin: vi.fn()
}));

vi.mock("../pages/Departments/DepartmentForm", () => ({
    default: ({ department, onSave, onCancel }) => (
        <div>
            <p>{department ? "Editing department" : "Creating department"}</p>
            <button onClick={() => onSave({
                departmentName: "Human Resources",
                description: "HR Department"
            })}>
                Save Test Department
            </button>
            <button onClick={onCancel}>Cancel Test Form</button>
        </div>
    )
}));

const departments = [
    {
        departmentId: 1,
        departmentName: "IT",
        description: "Information Technology"
    },
    {
        departmentId: 2,
        departmentName: "HR",
        description: "Human Resources"
    }
];

describe("Departments page", () => {
    beforeEach(() => {
        vi.clearAllMocks();
        isAdmin.mockReturnValue(true);
        getAllDepartments.mockResolvedValue(departments);
        createDepartment.mockResolvedValue({});
        updateDepartment.mockResolvedValue({});
        deleteDepartment.mockResolvedValue({});
        window.confirm = vi.fn().mockReturnValue(true);
    });

    afterEach(() => {
        vi.restoreAllMocks();
    });

    it("loads and displays departments", async () => {
        render(<Departments />);

        expect(await screen.findByText("Department Management")).toBeInTheDocument();
        expect(screen.getByText("IT")).toBeInTheDocument();
        expect(screen.getByText("HR")).toBeInTheDocument();
        expect(screen.getByText("Total Departments").parentElement)
            .toHaveTextContent("2");
    });

    it("shows loading error when departments cannot be loaded", async () => {
        getAllDepartments.mockRejectedValueOnce(new Error("API failed"));

        render(<Departments />);

        expect(await screen.findByText("Failed to load departments.")).toBeInTheDocument();
    });

    it("filters departments by search term", async () => {
        render(<Departments />);

        await screen.findByText("Department Management");

        fireEvent.change(
            screen.getByPlaceholderText("Search department name or description..."),
            { target: { value: "Technology" } }
        );

        expect(screen.getByText("IT")).toBeInTheDocument();
        expect(screen.queryByText("HR")).not.toBeInTheDocument();
    });

    it("clears the search term", async () => {
        render(<Departments />);

        await screen.findByText("Department Management");

        const search = screen.getByPlaceholderText("Search department name or description...");

        fireEvent.change(search, { target: { value: "Technology" } });
        fireEvent.click(screen.getByRole("button", { name: "Clear" }));

        expect(search).toHaveValue("");
        expect(screen.getByText("HR")).toBeInTheDocument();
    });

    it("allows admin to create a department", async () => {
        render(<Departments />);

        await screen.findByText("Department Management");

        fireEvent.click(screen.getByRole("button", { name: "+ Add Department" }));
        fireEvent.click(screen.getByRole("button", { name: "Save Test Department" }));

        await waitFor(() => {
            expect(createDepartment).toHaveBeenCalledWith({
                departmentName: "Human Resources",
                description: "HR Department"
            });
        });

        expect(await screen.findByText("Department created successfully.")).toBeInTheDocument();
    });

    it("allows admin to edit a department", async () => {
        render(<Departments />);

        await screen.findByText("Department Management");

        const editButtons = screen.getAllByRole("button", { name: "Edit" });
        fireEvent.click(editButtons[0]);

        expect(screen.getByText("Editing department")).toBeInTheDocument();

        fireEvent.click(screen.getByRole("button", { name: "Save Test Department" }));

        await waitFor(() => {
            expect(updateDepartment).toHaveBeenCalledWith(1, {
                departmentName: "Human Resources",
                description: "HR Department"
            });
        });

        expect(await screen.findByText("Department updated successfully.")).toBeInTheDocument();
    });

    it("allows admin to delete a department", async () => {
        render(<Departments />);

        await screen.findByText("Department Management");

        fireEvent.click(screen.getAllByRole("button", { name: "Delete" })[0]);

        await waitFor(() => {
            expect(deleteDepartment).toHaveBeenCalledWith(1);
        });

        expect(await screen.findByText("Department deleted successfully.")).toBeInTheDocument();
    });

    it("does not delete when confirmation is cancelled", async () => {
        window.confirm = vi.fn().mockReturnValue(false);

        render(<Departments />);

        await screen.findByText("Department Management");

        fireEvent.click(screen.getAllByRole("button", { name: "Delete" })[0]);

        expect(deleteDepartment).not.toHaveBeenCalled();
    });

    it("shows view-only UI for normal users", async () => {
        isAdmin.mockReturnValue(false);

        render(<Departments />);

        await screen.findByText("Department Management");

        expect(screen.queryByRole("button", { name: "+ Add Department" })).not.toBeInTheDocument();
        expect(screen.queryByRole("button", { name: "Edit" })).not.toBeInTheDocument();
        expect(screen.queryByRole("button", { name: "Delete" })).not.toBeInTheDocument();
        expect(screen.getAllByText("View Only")).toHaveLength(2);
    });
});
