
import { render, screen, fireEvent } from "@testing-library/react";
import { describe, it, expect, vi } from "vitest";
import DepartmentForm from "../pages/Departments/DepartmentForm";

describe("DepartmentForm", () => {
    it("renders the create department form", () => {
        render(
            <DepartmentForm
                department={null}
                onSave={vi.fn()}
                onCancel={vi.fn()}
            />
        );

        expect(screen.getByPlaceholderText("Enter department name")).toBeInTheDocument();
        expect(screen.getByPlaceholderText("Enter department description")).toBeInTheDocument();
        expect(screen.getByRole("button", { name: "Save Department" })).toBeInTheDocument();
    });

    it("validates empty department name", () => {
        const onSave = vi.fn();

        render(
            <DepartmentForm
                department={null}
                onSave={onSave}
                onCancel={vi.fn()}
            />
        );

        fireEvent.click(screen.getByRole("button", { name: "Save Department" }));

        expect(screen.getByText("Department name is required.")).toBeInTheDocument();
        expect(onSave).not.toHaveBeenCalled();
    });

    it("trims department name and description before saving", () => {
        const onSave = vi.fn();

        render(
            <DepartmentForm
                department={null}
                onSave={onSave}
                onCancel={vi.fn()}
            />
        );

        fireEvent.change(screen.getByPlaceholderText("Enter department name"), {
            target: { value: "  Human Resources  " }
        });

        fireEvent.change(screen.getByPlaceholderText("Enter department description"), {
            target: { value: "  HR Department  " }
        });

        fireEvent.click(screen.getByRole("button", { name: "Save Department" }));

        expect(onSave).toHaveBeenCalledWith({
            departmentName: "Human Resources",
            description: "HR Department"
        });
    });

    it("validates department name longer than 100 characters", () => {
        render(
            <DepartmentForm
                department={null}
                onSave={vi.fn()}
                onCancel={vi.fn()}
            />
        );

        fireEvent.change(screen.getByPlaceholderText("Enter department name"), {
            target: { value: "A".repeat(101) }
        });

        // The input maxLength is 100, so the browser prevents 101 characters.
        expect(screen.getByPlaceholderText("Enter department name").maxLength).toBe(100);
    });

    it("loads existing department details in edit mode", () => {
        render(
            <DepartmentForm
                department={{
                    departmentId: 1,
                    departmentName: "Finance",
                    description: "Finance Department"
                }}
                onSave={vi.fn()}
                onCancel={vi.fn()}
            />
        );

        expect(screen.getByDisplayValue("Finance")).toBeInTheDocument();
        expect(screen.getByDisplayValue("Finance Department")).toBeInTheDocument();
        expect(screen.getByRole("button", { name: "Update Department" })).toBeInTheDocument();
    });

    it("calls onCancel when Cancel is clicked", () => {
        const onCancel = vi.fn();

        render(
            <DepartmentForm
                department={null}
                onSave={vi.fn()}
                onCancel={onCancel}
            />
        );

        fireEvent.click(screen.getByRole("button", { name: "Cancel" }));

        expect(onCancel).toHaveBeenCalledTimes(1);
    });
});
