
import { render, screen, fireEvent, act } from "@testing-library/react";
import { describe, it, expect, vi, beforeEach, afterEach } from "vitest";
import Toast from "../components/Toast/Toast";

describe("Toast component", () => {
    beforeEach(() => {
        vi.useFakeTimers();
    });

    afterEach(() => {
        vi.runOnlyPendingTimers();
        vi.useRealTimers();
    });

    it("displays the toast message", () => {
        render(
            <Toast
                message="Employee created successfully"
                onClose={vi.fn()}
            />
        );

        expect(screen.getByRole("alert"))
            .toHaveTextContent("Employee created successfully");
    });

    it("uses success styling by default", () => {
        render(
            <Toast
                message="Success message"
                onClose={vi.fn()}
            />
        );

        expect(screen.getByRole("alert"))
            .toHaveStyle({ color: "rgb(25, 135, 84)" });
    });

    it("uses error styling when type is error", () => {
        render(
            <Toast
                message="Something went wrong"
                type="error"
                onClose={vi.fn()}
            />
        );

        expect(screen.getByRole("alert"))
            .toHaveStyle({ color: "rgb(220, 53, 69)" });
    });

    it("calls onClose when close button is clicked", () => {
        const onClose = vi.fn();

        render(
            <Toast
                message="Test message"
                onClose={onClose}
            />
        );

        fireEvent.click(screen.getByRole("button", { name: "×" }));

        expect(onClose).toHaveBeenCalledTimes(1);
    });

    it("automatically closes after 3 seconds", () => {
        const onClose = vi.fn();

        render(
            <Toast
                message="Temporary message"
                onClose={onClose}
            />
        );

        act(() => {
            vi.advanceTimersByTime(2999);
        });

        expect(onClose).not.toHaveBeenCalled();

        act(() => {
            vi.advanceTimersByTime(1);
        });

        expect(onClose).toHaveBeenCalledTimes(1);
    });

    it("does not render when message is empty", () => {
        const onClose = vi.fn();

        const { container } = render(
            <Toast message="" onClose={onClose} />
        );

        expect(container.firstChild).toBeNull();
        expect(onClose).not.toHaveBeenCalled();
    });

    it("clears the timer when component unmounts", () => {
        const onClose = vi.fn();

        const { unmount } = render(
            <Toast
                message="Temporary message"
                onClose={onClose}
            />
        );

        unmount();

        act(() => {
            vi.advanceTimersByTime(3000);
        });

        expect(onClose).not.toHaveBeenCalled();
    });
});
