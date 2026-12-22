import { useEffect, useState } from "react";
import {
    getAllEmployees,
    getEmployeeHistory
} from "../../services/employeeService";

function EmployeeHistory() {

    const [employees, setEmployees] = useState([]);
    const [selectedEmployeeId, setSelectedEmployeeId] = useState("");
    const [history, setHistory] = useState([]);
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState("");

    useEffect(() => {
        loadEmployees();
    }, []);

    const loadEmployees = async () => {
        try {
            const data = await getAllEmployees();
            setEmployees(data);
        } catch (error) {
            setError("Unable to load employees.");
        }
    };
    useEffect(() => {
        if (!selectedEmployeeId) {
            setHistory([]);
            return;
        }
        
        loadHistory(selectedEmployeeId);
    }, [selectedEmployeeId]);

    const loadHistory = async (employeeId) => {
        try {
            setLoading(true);
            setError("");

            const data = await getEmployeeHistory(employeeId);
            setHistory(data);
        } catch (error) {
            setError("Unable to load employee history.");
        } finally {
            setLoading(false);
        }
    };
    return (
        <div className="container mt-4">
            <h2>Employee History</h2>

            <div className="mb-3">
                <label className="form-label">Select Employee</label>

                <select
                    className="form-select"
                    value={selectedEmployeeId}
                    onChange={(e) => setSelectedEmployeeId(e.target.value)}
                >
                    <option value="">-- Select Employee --</option>

                    {employees.map((employee) => (
                        <option
                            key={employee.employeeId}
                            value={employee.employeeId}
                        >
                            {employee.fullName}
                        </option>
                    ))}
                </select>
            </div>
            {loading && (
                <p className="text-primary">Loading employee history...</p>
            )}

            {error && (
                <div className="alert alert-danger">{error}</div>
            )}

            {!loading && !error && selectedEmployeeId && history.length === 0 && (
                <div className="alert alert-info">
                    No history records found for this employee.
                </div>
            )}
            {!loading && !error && history.length > 0 && (
                <div className="table-responsive mt-4">
                    <table className="table table-bordered table-striped">
                        <thead className="table-dark">
                            <tr>
                                <th>Action</th>
                                <th>Old Value</th>
                                <th>New Value</th>
                                <th>Changed By</th>
                                <th>Changed At</th>
                            </tr>
                        </thead>

                        <tbody>
                            {history.map((item) => (
                                <tr key={item.historyId}>
                                    <td>{item.action}</td>
                                    <td>{item.oldValue || "-"}</td>
                                    <td>{item.newValue || "-"}</td>
                                    <td>{item.changedBy}</td>
                                    <td>
                                        {new Date(item.changedAtUtc).toLocaleString("en-IN")}
                                    </td>
                                </tr>
                            ))}
                        </tbody>
                    </table>
                </div>
            )}
        </div>
    );
}

export default EmployeeHistory;