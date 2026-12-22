
import { useEffect, useState } from "react";

import {
    checkIn,
    checkOut,
    getMyAttendance
} from "../../services/attendanceService";

function Attendance() {

    const [attendance, setAttendance] = useState([]);
    const [loading, setLoading] = useState(true);
    const [processing, setProcessing] = useState(false);
    const [error, setError] = useState("");
    const [success, setSuccess] = useState("");

    // Matches the UTC attendance date currently used by the backend.
    const today = new Date().toISOString().slice(0, 10);

    const todayAttendance = attendance.find(
        item => item.attendanceDate === today
    );

    const loadAttendance = async () => {
        try {
            setLoading(true);
            setError("");

            const data = await getMyAttendance();
            setAttendance(data);
        } catch (err) {
            setError(
                err.response?.data?.message ||
                "Failed to load attendance."
            );
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        loadAttendance();
    }, []);

    const handleCheckIn = async () => {
        try {
            setProcessing(true);
            setError("");
            setSuccess("");

            await checkIn();

            setSuccess("Checked in successfully!");
            await loadAttendance();
        } catch (err) {
            setError(
                err.response?.data?.message ||
                "Unable to check in."
            );
        } finally {
            setProcessing(false);
        }
    };

    const handleCheckOut = async () => {
        try {
            setProcessing(true);
            setError("");
            setSuccess("");

            await checkOut();

            setSuccess("Checked out successfully!");
            await loadAttendance();
        } catch (err) {
            setError(
                err.response?.data?.message ||
                "Unable to check out."
            );
        } finally {
            setProcessing(false);
        }
    };

    const formatTime = (value) => {
        if (!value) return "--";

        return new Date(value).toLocaleTimeString("en-IN", {
            hour: "2-digit",
            minute: "2-digit",
            hour12: true
        });
    };

    if (loading) {
        return (
            <div className="container-fluid p-4">
                <div className="text-center py-5">
                    <div className="spinner-border text-primary" />
                    <p className="mt-2">Loading attendance...</p>
                </div>
            </div>
        );
    }

    return (
        <div className="container-fluid p-3 p-md-4">

            <div className="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-4">
                <div>
                    <h2 className="fw-bold mb-1">My Attendance</h2>
                    <p className="text-muted mb-0">
                        Manage your daily attendance.
                    </p>
                </div>

                <button
                    className="btn btn-outline-primary"
                    onClick={loadAttendance}
                    disabled={processing}
                >
                    <i className="bi bi-arrow-clockwise me-2"></i>
                    Refresh
                </button>
            </div>

            {error && (
                <div className="alert alert-danger">
                    {error}
                </div>
            )}

            {success && (
                <div className="alert alert-success">
                    {success}
                </div>
            )}

            <div className="card shadow-sm border-0 mb-4">
                <div className="card-body p-4">

                    <h5 className="fw-bold mb-3">
                        Today's Attendance
                    </h5>

                    <div className="row g-3 mb-4">

                        <div className="col-md-4">
                            <div className="p-3 bg-light rounded">
                                <small className="text-muted">
                                    Attendance Status
                                </small>

                                <h5 className="mt-2 mb-0">
                                    {!todayAttendance
                                        ? "Not Checked In"
                                        : todayAttendance.checkOutTimeUtc
                                            ? "Completed"
                                            : "Checked In"}
                                </h5>
                            </div>
                        </div>

                        <div className="col-md-4">
                            <div className="p-3 bg-light rounded">
                                <small className="text-muted">
                                    Check-in Time
                                </small>

                                <h5 className="mt-2 mb-0">
                                    {formatTime(
                                        todayAttendance?.checkInTimeUtc
                                    )}
                                </h5>
                            </div>
                        </div>

                        <div className="col-md-4">
                            <div className="p-3 bg-light rounded">
                                <small className="text-muted">
                                    Check-out Time
                                </small>

                                <h5 className="mt-2 mb-0">
                                    {formatTime(
                                        todayAttendance?.checkOutTimeUtc
                                    )}
                                </h5>
                            </div>
                        </div>

                    </div>

                    <div className="d-flex flex-wrap gap-3">

                        <button
                            className="btn btn-success px-4"
                            onClick={handleCheckIn}
                            disabled={processing || !!todayAttendance}
                        >
                            <i className="bi bi-box-arrow-in-right me-2"></i>
                            {processing ? "Processing..." : "Check In"}
                        </button>

                        <button
                            className="btn btn-danger px-4"
                            onClick={handleCheckOut}
                            disabled={
                                processing ||
                                !todayAttendance ||
                                !!todayAttendance.checkOutTimeUtc
                            }
                        >
                            <i className="bi bi-box-arrow-right me-2"></i>
                            {processing ? "Processing..." : "Check Out"}
                        </button>

                    </div>

                </div>
            </div>

            <div className="card shadow-sm border-0">
                <div className="card-body p-3 p-md-4">

                    <h5 className="fw-bold mb-3">
                        Attendance History
                    </h5>

                    <div className="table-responsive">
                        <table className="table table-hover align-middle">

                            <thead className="table-light">
                                <tr>
                                    <th>Date</th>
                                    <th>Check In</th>
                                    <th>Check Out</th>
                                    <th>Status</th>
                                </tr>
                            </thead>

                            <tbody>
                                {attendance.length === 0 ? (
                                    <tr>
                                        <td colSpan="4" className="text-center py-4">
                                            No attendance records found.
                                        </td>
                                    </tr>
                                ) : (
                                    attendance.map(item => (
                                        <tr key={item.attendanceId}>
                                            <td>{item.attendanceDate}</td>

                                            <td>
                                                {formatTime(item.checkInTimeUtc)}
                                            </td>

                                            <td>
                                                {formatTime(item.checkOutTimeUtc)}
                                            </td>

                                            <td>
                                                <span className={`badge ${
                                                    item.checkOutTimeUtc
                                                        ? "bg-success"
                                                        : "bg-warning text-dark"
                                                }`}>
                                                    {item.checkOutTimeUtc
                                                        ? "Completed"
                                                        : "In Progress"}
                                                </span>
                                            </td>
                                        </tr>
                                    ))
                                )}
                            </tbody>

                        </table>
                    </div>

                </div>
            </div>

        </div>
    );
}

export default Attendance;
