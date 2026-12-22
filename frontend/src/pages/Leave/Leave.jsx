
import { useEffect, useState } from "react";
import {
    createLeaveRequest,
    getMyLeaveRequests
} from "../../services/leaveService";

function Leave() {

    const [leaveRequests, setLeaveRequests] = useState([]);
    const [startDate, setStartDate] = useState("");
    const [endDate, setEndDate] = useState("");
    const [reason, setReason] = useState("");

    const [loading, setLoading] = useState(true);
    const [submitting, setSubmitting] = useState(false);
    const [error, setError] = useState("");
    const [success, setSuccess] = useState("");

    const loadLeaveRequests = async () => {
        try {
            setLoading(true);
            const data = await getMyLeaveRequests();
            setLeaveRequests(data);
        } catch (err) {
            setError("Unable to load leave requests.");
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        loadLeaveRequests();
    }, []);

    const handleSubmit = async (e) => {
        e.preventDefault();

        setError("");
        setSuccess("");

        if (endDate < startDate) {
            setError("End date cannot be earlier than start date.");
            return;
        }

        if (!reason.trim()) {
            setError("Please enter a reason for leave.");
            return;
        }

        try {
            setSubmitting(true);

            await createLeaveRequest({
                startDate,
                endDate,
                reason: reason.trim()
            });

            setSuccess("Leave request submitted successfully.");

            setStartDate("");
            setEndDate("");
            setReason("");

            await loadLeaveRequests();
        } catch (err) {
            setError(
                err.response?.data?.message ||
                "Unable to submit leave request."
            );
        } finally {
            setSubmitting(false);
        }
    };

    const getStatusClass = (status) => {
        switch (status) {
            case "Approved":
                return "bg-success";
            case "Rejected":
                return "bg-danger";
            default:
                return "bg-warning text-dark";
        }
    };

    return (
        <div className="container-fluid py-4">

            <div className="mb-4">
                <h2>My Leave</h2>
                <p className="text-muted">
                    Apply for leave and track your requests.
                </p>
            </div>

            {error && (
                <div className="alert alert-danger">{error}</div>
            )}

            {success && (
                <div className="alert alert-success">{success}</div>
            )}

            <div className="card shadow-sm mb-4">
                <div className="card-header">
                    <h5 className="mb-0">Apply for Leave</h5>
                </div>

                <div className="card-body">
                    <form onSubmit={handleSubmit}>

                        <div className="row">

                            <div className="col-md-4 mb-3">
                                <label htmlFor="startDate" className="form-label">
                                    Start Date
                                </label>
                                <input
                                    id="startDate"
                                    type="date"
                                    className="form-control"
                                    value={startDate}
                                    onChange={(e) => setStartDate(e.target.value)}
                                    required
                                />
                            </div>

                            <div className="col-md-4 mb-3">
                                <label htmlFor="endDate" className="form-label">
                                    End Date
                                </label>
                                <input
                                    id="endDate"
                                    type="date"
                                    className="form-control"
                                    value={endDate}
                                    min={startDate || undefined}
                                    onChange={(e) => setEndDate(e.target.value)}
                                    required
                                />
                            </div>

                            <div className="col-md-4 mb-3">
                                <label htmlFor="reason" className="form-label">
                                    Reason
                                </label>
                                <textarea
                                    id="reason"
                                    className="form-control"
                                    rows="2"
                                    maxLength="500"
                                    value={reason}
                                    onChange={(e) => setReason(e.target.value)}
                                    placeholder="Enter reason for leave"
                                    required
                                />
                            </div>

                        </div>

                        <button
                            type="submit"
                            className="btn btn-primary"
                            disabled={submitting}
                        >
                            {submitting ? "Submitting..." : "Submit Request"}
                        </button>

                    </form>
                </div>
            </div>

            <div className="card shadow-sm">
                <div className="card-header">
                    <h5 className="mb-0">My Leave History</h5>
                </div>

                <div className="card-body">

                    {loading ? (
                        <p>Loading leave requests...</p>
                    ) : leaveRequests.length === 0 ? (
                        <p className="text-muted">
                            No leave requests found.
                        </p>
                    ) : (
                        <div className="table-responsive">
                            <table className="table table-hover align-middle">
                                <thead>
                                    <tr>
                                        <th>Start Date</th>
                                        <th>End Date</th>
                                        <th>Reason</th>
                                        <th>Status</th>
                                        <th>Admin Comments</th>
                                    </tr>
                                </thead>

                                <tbody>
                                    {leaveRequests.map((leave) => (
                                        <tr key={leave.leaveRequestId}>
                                            <td>{leave.startDate}</td>
                                            <td>{leave.endDate}</td>
                                            <td>{leave.reason}</td>
                                            <td>
                                                <span className={`badge ${getStatusClass(leave.status)}`}>
                                                    {leave.status}
                                                </span>
                                            </td>
                                            <td>
                                                {leave.adminComments || "-"}
                                            </td>
                                        </tr>
                                    ))}
                                </tbody>
                            </table>
                        </div>
                    )}

                </div>
            </div>

        </div>
    );
}

export default Leave;
