
import { render, screen, fireEvent, waitFor } from "@testing-library/react";
import { describe, it, expect, vi, beforeEach } from "vitest";
import Attendance from "../pages/Attendance/Attendance";

import {
    checkIn,
    checkOut,
    getMyAttendance
} from "../services/attendanceService";

vi.mock("../services/attendanceService", () => ({
    checkIn: vi.fn(),
    checkOut: vi.fn(),
    getMyAttendance: vi.fn()
}));

const today = new Date().toISOString().slice(0, 10);

const todayRecord = {
    attendanceId: 1,
    attendanceDate: today,
    checkInTimeUtc: "2026-12-21T09:00:00Z",
    checkOutTimeUtc: null
};

const completedRecord = {
    attendanceId: 2,
    attendanceDate: "2026-12-20",
    checkInTimeUtc: "2026-12-20T09:00:00Z",
    checkOutTimeUtc: "2026-12-20T18:00:00Z"
};

describe("Attendance page", () => {
    beforeEach(() => {
        vi.clearAllMocks();

        getMyAttendance.mockResolvedValue([]);
        checkIn.mockResolvedValue({});
        checkOut.mockResolvedValue({});
    });

    it("shows loading while attendance is being fetched", () => {
        getMyAttendance.mockReturnValue(new Promise(() => { }));

        render(<Attendance />);

        expect(screen.getByText("Loading attendance..."))
            .toBeInTheDocument();
    });

    it("displays empty attendance history when no records exist", async () => {
        render(<Attendance />);

        expect(
            await screen.findByText("No attendance records found.")
        ).toBeInTheDocument();

        expect(screen.getByText("Not Checked In")).toBeInTheDocument();
        expect(screen.getByRole("button", { name: /Check In/i }))
            .toBeEnabled();
        expect(screen.getByRole("button", { name: /Check Out/i }))
            .toBeDisabled();
    });

    it("displays today's checked-in status and attendance history", async () => {
        getMyAttendance.mockResolvedValue([
            todayRecord,
            completedRecord
        ]);

        render(<Attendance />);

        expect(await screen.findByText("Checked In"))
            .toBeInTheDocument();

        expect(screen.getByText(today)).toBeInTheDocument();
        expect(screen.getByText("2026-12-20")).toBeInTheDocument();

        expect(screen.getByText("In Progress")).toBeInTheDocument();
        expect(screen.getByText("Completed")).toBeInTheDocument();

        expect(screen.getByRole("button", { name: /Check In/i }))
            .toBeDisabled();

        expect(screen.getByRole("button", { name: /Check Out/i }))
            .toBeEnabled();
    });

    it("displays completed status when today's attendance is checked out", async () => {
        getMyAttendance.mockResolvedValue([
            {
                ...todayRecord,
                checkOutTimeUtc: "2026-12-21T18:00:00Z"
            }
        ]);

        render(<Attendance />);

        expect(await screen.findAllByText("Completed"))
            .toHaveLength(2);

        expect(screen.getByRole("button", { name: /Check In/i }))
            .toBeDisabled();

        expect(screen.getByRole("button", { name: /Check Out/i }))
            .toBeDisabled();
    });

    it("shows an error when attendance loading fails", async () => {
        getMyAttendance.mockRejectedValueOnce({
            response: {
                data: {
                    message: "Attendance API unavailable"
                }
            }
        });

        render(<Attendance />);

        expect(
            await screen.findByText("Attendance API unavailable")
        ).toBeInTheDocument();
    });

    it("checks in successfully and reloads attendance", async () => {
        getMyAttendance
            .mockResolvedValueOnce([])
            .mockResolvedValueOnce([todayRecord]);

        render(<Attendance />);

        fireEvent.click(
            await screen.findByRole("button", { name: /Check In/i })
        );

        await waitFor(() => {
            expect(checkIn).toHaveBeenCalledTimes(1);
            expect(getMyAttendance).toHaveBeenCalledTimes(2);
        });

        expect(
            await screen.findByText("Checked in successfully!")
        ).toBeInTheDocument();

        expect(screen.getByText("Checked In")).toBeInTheDocument();
    });

    it("checks out successfully and reloads attendance", async () => {
        getMyAttendance
            .mockResolvedValueOnce([todayRecord])
            .mockResolvedValueOnce([
                {
                    ...todayRecord,
                    checkOutTimeUtc: "2026-12-21T18:00:00Z"
                }
            ]);

        render(<Attendance />);

        fireEvent.click(
            await screen.findByRole("button", { name: /Check Out/i })
        );

        await waitFor(() => {
            expect(checkOut).toHaveBeenCalledTimes(1);
            expect(getMyAttendance).toHaveBeenCalledTimes(2);
        });

        expect(
            await screen.findByText("Checked out successfully!")
        ).toBeInTheDocument();
    });

    it("shows an error when check-in fails", async () => {
        checkIn.mockRejectedValueOnce({
            response: {
                data: {
                    message: "Already checked in"
                }
            }
        });

        render(<Attendance />);

        fireEvent.click(
            await screen.findByRole("button", { name: /Check In/i })
        );

        expect(
            await screen.findByText("Already checked in")
        ).toBeInTheDocument();
    });

    it("refreshes attendance when Refresh is clicked", async () => {
        render(<Attendance />);

        await screen.findByText("No attendance records found.");

        fireEvent.click(screen.getByRole("button", { name: /Refresh/i }));

        await waitFor(() => {
            expect(getMyAttendance).toHaveBeenCalledTimes(2);
        });
    });
});
