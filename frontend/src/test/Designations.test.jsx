
import { render, screen, fireEvent, waitFor } from "@testing-library/react";
import { describe, it, expect, vi, beforeEach, afterEach } from "vitest";
import Designations from "../pages/Designations/Designations";

import {
    getAllDesignations,
    createDesignation,
    updateDesignation,
    deleteDesignation
} from "../services/designationService";

import { isAdmin } from "../services/authService";

vi.mock("../services/designationService", () => ({
    getAllDesignations: vi.fn(),
    createDesignation: vi.fn(),
    updateDesignation: vi.fn(),
    deleteDesignation: vi.fn()
}));

vi.mock("../services/authService", () => ({
    isAdmin: vi.fn()
}));

vi.mock("../pages/Designations/DesignationForm", () => ({
    default: ({ designation, onSave, onCancel }) => (
        <div>
            <p>{designation ? "Editing designation" : "Creating designation"}</p>

            <button onClick={() => onSave({
                designationName: "Senior Developer"
            })}>
                Save Test Designation
            </button>

            <button onClick={onCancel}>
                Cancel Test Form
            </button>
        </div>
    )
}));

const designations = [
    {
        designationId: 1,
        designationName: "Developer"
    },
    {
        designationId: 2,
        designationName: "Tester"
    }
];

describe("Designations page", () => {
    beforeEach(() => {
        vi.clearAllMocks();

        isAdmin.mockReturnValue(true);
        getAllDesignations.mockResolvedValue(designations);
        createDesignation.mockResolvedValue({});
        updateDesignation.mockResolvedValue({});
        deleteDesignation.mockResolvedValue({});

        window.confirm = vi.fn().mockReturnValue(true);
    });

    afterEach(() => {
        vi.restoreAllMocks();
    });

    it("loads and displays designations", async () => {
        render(<Designations />);

        expect(await screen.findByText("Designation Management"))
            .toBeInTheDocument();

        expect(screen.getByText("Developer")).toBeInTheDocument();
        expect(screen.getByText("Tester")).toBeInTheDocument();

        expect(
            screen.getByText("Total Designations").parentElement
        ).toHaveTextContent("2");
    });

    it("shows loading error when designations cannot be loaded", async () => {
        getAllDesignations.mockRejectedValueOnce(new Error("API failed"));

        render(<Designations />);

        expect(
            await screen.findByText("Failed to load designations.")
        ).toBeInTheDocument();
    });

    it("filters designations by search term", async () => {
        render(<Designations />);

        await screen.findByText("Designation Management");

        fireEvent.change(
            screen.getByPlaceholderText("Search designation name..."),
            { target: { value: "Developer" } }
        );

        expect(screen.getByText("Developer")).toBeInTheDocument();
        expect(screen.queryByText("Tester")).not.toBeInTheDocument();
    });

    it("clears the search term", async () => {
        render(<Designations />);

        await screen.findByText("Designation Management");

        const search = screen.getByPlaceholderText("Search designation name...");

        fireEvent.change(search, {
            target: { value: "Developer" }
        });

        fireEvent.click(screen.getByRole("button", { name: "Clear" }));

        expect(search).toHaveValue("");
        expect(screen.getByText("Tester")).toBeInTheDocument();
    });

    it("allows admin to create a designation", async () => {
        render(<Designations />);

        await screen.findByText("Designation Management");

        fireEvent.click(
            screen.getByRole("button", { name: "+ Add Designation" })
        );

        fireEvent.click(
            screen.getByRole("button", { name: "Save Test Designation" })
        );

        await waitFor(() => {
            expect(createDesignation).toHaveBeenCalledWith({
                designationName: "Senior Developer"
            });
        });

        expect(
            await screen.findByText("Designation created successfully.")
        ).toBeInTheDocument();
    });

    it("allows admin to edit a designation", async () => {
        render(<Designations />);

        await screen.findByText("Designation Management");

        fireEvent.click(
            screen.getAllByRole("button", { name: "Edit" })[0]
        );

        expect(screen.getByText("Editing designation"))
            .toBeInTheDocument();

        fireEvent.click(
            screen.getByRole("button", { name: "Save Test Designation" })
        );

        await waitFor(() => {
            expect(updateDesignation).toHaveBeenCalledWith(1, {
                designationName: "Senior Developer"
            });
        });

        expect(
            await screen.findByText("Designation updated successfully.")
        ).toBeInTheDocument();
    });

    it("allows admin to delete a designation", async () => {
        render(<Designations />);

        await screen.findByText("Designation Management");

        fireEvent.click(
            screen.getAllByRole("button", { name: "Delete" })[0]
        );

        await waitFor(() => {
            expect(deleteDesignation).toHaveBeenCalledWith(1);
        });

        expect(
            await screen.findByText("Designation deleted successfully.")
        ).toBeInTheDocument();
    });

    it("does not delete when confirmation is cancelled", async () => {
        window.confirm = vi.fn().mockReturnValue(false);

        render(<Designations />);

        await screen.findByText("Designation Management");

        fireEvent.click(
            screen.getAllByRole("button", { name: "Delete" })[0]
        );

        expect(deleteDesignation).not.toHaveBeenCalled();
    });

    it("shows view-only UI for normal users", async () => {
        isAdmin.mockReturnValue(false);

        render(<Designations />);

        await screen.findByText("Designation Management");

        expect(
            screen.queryByRole("button", { name: "+ Add Designation" })
        ).not.toBeInTheDocument();

        expect(
            screen.queryByRole("button", { name: "Edit" })
        ).not.toBeInTheDocument();

        expect(
            screen.queryByRole("button", { name: "Delete" })
        ).not.toBeInTheDocument();

        expect(screen.getAllByText("View Only")).toHaveLength(2);
    });
});
