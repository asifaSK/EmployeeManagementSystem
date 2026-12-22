
import { useEffect, useState } from "react";

import {
    getAllLeaveRequests,
    updateLeaveStatus
} from "../../services/leaveService";

function AdminLeave() {

    const [leaveRequests, setLeaveRequests] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState("");
    const [success, setSuccess] = useState("");

    const [comments, setComments] = useState({});

    const loadLeaveRequests = async () => {
        try {
            setLoading(true);
            const data = await getAllLeaveRequests();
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

    const handleStatusUpdate = async (id, status) => {

        setError("");
        setSuccess("");

        try {
            await updateLeaveStatus(id, {
                status,
                adminComments: comments[id] || ""
            });

            setSuccess(`Leave request ${status.toLowerCase()} successfully.`);

            await loadLeaveRequests();

        } catch (err) {
            setError(
                err.response?.data?.message ||
                "Unable to update leave status."
            );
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
                <h2>Leave Management</h2>
                <p className="text-muted">
                    Review and manage employee leave requests.
                </p>
            </div>

            {error && (
                <div className="alert alert-danger">{error}</div>
            )}

            {success && (
                <div className="alert alert-success">{success}</div>
            )}

            <div className="card shadow-sm">

                <div className="card-header">
                    <h5 className="mb-0">All Leave Requests</h5>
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
                                        <th>Employee</th>
                                        <th>Start Date</th>
                                        <th>End Date</th>
                                        <th>Reason</th>
                                        <th>Status</th>
                                        <th>Admin Comments</th>
                                        <th>Actions</th>
                                    </tr>
                                </thead>

                                <tbody>

                                    {leaveRequests.map((leave) => (

                                        <tr key={leave.leaveRequestId}>

                                            <td>{leave.employeeName}</td>
                                            <td>{leave.startDate}</td>
                                            <td>{leave.endDate}</td>
                                            <td>{leave.reason}</td>

                                            <td>
                                                <span className={`badge ${getStatusClass(leave.status)}`}>
                                                    {leave.status}
                                                </span>
                                            </td>

                                            <td style={{ minWidth: "180px" }}>
                                                {leave.status === "Pending" ? (
                                                    <textarea
                                                        className="form-control"
                                                        rows="2"
                                                        maxLength="500"
                                                        placeholder="Optional comments"
                                                        value={comments[leave.leaveRequestId] || ""}
                                                        onChange={(e) =>
                                                            setComments({
                                                                ...comments,
                                                                [leave.leaveRequestId]: e.target.value
                                                            })
                                                        }
                                                    />
                                                ) : (
                                                    leave.adminComments || "-"
                                                )}
                                            </td>

                                            <td style={{ minWidth: "160px" }}>

                                                {leave.status === "Pending" ? (
                                                    <div className="d-flex gap-2">

                                                        <button
                                                            className="btn btn-success btn-sm"
                                                            onClick={() =>
                                                                handleStatusUpdate(
                                                                    leave.leaveRequestId,
                                                                    "Approved"
                                                                )
                                                            }
                                                        >
                                                            Approve
                                                        </button>

                                                        <button
                                                            className="btn btn-danger btn-sm"
                                                            onClick={() =>
                                                                handleStatusUpdate(
                                                                    leave.leaveRequestId,
                                                                    "Rejected"
                                                                )
                                                            }
                                                        >
                                                            Reject
                                                        </button>

                                                    </div>
                                                ) : (
                                                    <span className="text-muted">
                                                        Completed
                                                    </span>
                                                )}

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

export default AdminLeave;
