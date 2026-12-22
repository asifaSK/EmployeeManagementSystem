
import { useEffect, useState } from "react";
import { getAllAttendance } from "../../services/attendanceService";
import { getAllEmployees } from "../../services/employeeService";

function AdminAttendance() {

    const [attendance, setAttendance] = useState([]);
    const [employees, setEmployees] = useState([]);
    const [date, setDate] = useState(
        new Date().toISOString().slice(0, 10)
    );
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState("");

    const loadAttendance = async (selectedDate = date) => {
        try {
            setLoading(true);
            setError("");

            const [attendanceData, employeeData] = await Promise.all([
                getAllAttendance(selectedDate),
                getAllEmployees()
            ]);

            setAttendance(attendanceData);
            setEmployees(employeeData);
        } catch (err) {
            setError(
                err.response?.data?.message ||
                "Failed to load attendance records."
            );
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        loadAttendance();
    }, []);
    const activeEmployees = employees.filter(
        employee => employee.isActive
    );

    const totalActiveEmployees = activeEmployees.length;

    const activeEmployeeIds = new Set(
        activeEmployees.map(employee => employee.employeeId)
    );

    const presentEmployees = new Set(
        attendance
            .filter(item => activeEmployeeIds.has(item.employeeId))
            .map(item => item.employeeId)
    );

    const presentCount = presentEmployees.size;

    const absentCount = totalActiveEmployees - presentCount;

    const notCheckedOutCount = attendance.filter(
        item =>
            activeEmployeeIds.has(item.employeeId) &&
            !item.checkOutTimeUtc
    ).length;
    const formatTime = (value) => {
        if (!value) return "--";

        return new Date(value).toLocaleTimeString("en-IN", {
            hour: "2-digit",
            minute: "2-digit",
            hour12: true
        });
    };
  
    return (
        <div className="container-fluid p-3 p-md-4">

            <div className="mb-4">
                <h2 className="fw-bold mb-1">
                    Attendance Management
                </h2>

                <p className="text-muted mb-0">
                    View employee attendance records.
                </p>
            </div>

            {error && (
                <div className="alert alert-danger">
                    {error}
                </div>
            )}
            {/* Attendance Dashboard Statistics */}
            <div className="row g-3 mb-4">

                <div className="col-12 col-sm-6 col-xl-3">
                    <div className="card shadow-sm border-0 h-100">
                        <div className="card-body">
                            <div className="text-muted small">
                                Total Active Employees
                            </div>
                            <h3 className="fw-bold mt-2 mb-0">
                                {loading ? "--" : totalActiveEmployees}
                            </h3>
                            <i className="bi bi-people text-primary fs-3"></i>
                        </div>
                    </div>
                </div>

                <div className="col-12 col-sm-6 col-xl-3">
                    <div className="card shadow-sm border-0 h-100">
                        <div className="card-body">
                            <div className="text-muted small">
                                Present Employees
                            </div>
                            <h3 className="fw-bold text-success mt-2 mb-0">
                                {loading ? "--" : presentCount}
                            </h3>
                            <i className="bi bi-person-check text-success fs-3"></i>
                        </div>
                    </div>
                </div>

                <div className="col-12 col-sm-6 col-xl-3">
                    <div className="card shadow-sm border-0 h-100">
                        <div className="card-body">
                            <div className="text-muted small">
                                Absent Employees
                            </div>
                            <h3 className="fw-bold text-danger mt-2 mb-0">
                                {loading ? "--" : absentCount}
                            </h3>
                            <i className="bi bi-person-x text-danger fs-3"></i>
                        </div>
                    </div>
                </div>

                <div className="col-12 col-sm-6 col-xl-3">
                    <div className="card shadow-sm border-0 h-100">
                        <div className="card-body">
                            <div className="text-muted small">
                                Not Checked Out
                            </div>
                            <h3 className="fw-bold text-warning mt-2 mb-0">
                                {loading ? "--" : notCheckedOutCount}
                            </h3>
                            <i className="bi bi-clock-history text-warning fs-3"></i>
                        </div>
                    </div>
                </div>

            </div>

            <div className="card shadow-sm border-0 mb-4">
                <div className="card-body">

                    <div className="row align-items-end g-3">

                        <div className="col-md-4">
                            <label className="form-label fw-semibold">
                                Filter by Date
                            </label>

                            <input
                                type="date"
                                className="form-control"
                                value={date}
                                onChange={(e) => setDate(e.target.value)}
                            />
                        </div>

                        <div className="col-md-3">
                            <button
                                className="btn btn-primary w-100"
                                onClick={() => loadAttendance(date)}
                                disabled={loading}
                            >
                                <i className="bi bi-search me-2"></i>
                                Search
                            </button>
                        </div>

                        <div className="col-md-3">
                            <button
                                className="btn btn-outline-secondary w-100"
                                onClick={() => {
                                    const today = new Date()
                                        .toISOString().slice(0, 10);

                                    setDate(today);
                                    loadAttendance(today);
                                }}
                                disabled={loading}
                            >
                                Today
                            </button>
                        </div>

                    </div>

                </div>
            </div>

            <div className="card shadow-sm border-0">
                <div className="card-body p-3 p-md-4">

                    <div className="d-flex justify-content-between align-items-center mb-3">
                        <h5 className="fw-bold mb-0">
                            Attendance Records
                        </h5>

                        <span className="badge bg-primary">
                            {attendance.length} Records
                        </span>
                    </div>

                    {loading ? (
                        <div className="text-center py-5">
                            <div className="spinner-border text-primary" />
                            <p className="mt-2">Loading records...</p>
                        </div>
                    ) : (
                        <div className="table-responsive">

                            <table className="table table-hover align-middle">

                                <thead className="table-light">
                                    <tr>
                                        <th>Employee ID</th>
                                        <th>Employee Name</th>
                                        <th>Date</th>
                                        <th>Check In</th>
                                        <th>Check Out</th>
                                        <th>Status</th>
                                    </tr>
                                </thead>

                                <tbody>
                                    {attendance.length === 0 ? (
                                        <tr>
                                            <td colSpan="6" className="text-center py-4">
                                                No attendance records found.
                                            </td>
                                        </tr>
                                    ) : (
                                        attendance.map(item => (
                                            <tr key={item.attendanceId}>
                                                <td>{item.employeeId}</td>
                                                <td>{item.employeeName}</td>
                                                <td>{item.attendanceDate}</td>
                                                <td>{formatTime(item.checkInTimeUtc)}</td>
                                                <td>{formatTime(item.checkOutTimeUtc)}</td>
                                                <td>
                                                    <span className={`badge ${item.checkOutTimeUtc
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
                    )}

                </div>
            </div>

        </div>
    );
}

export default AdminAttendance;
