
import { useEffect, useState } from "react";
import {
    getAllDepartments,
    createDepartment,
    updateDepartment,
    deleteDepartment
} from "../../services/departmentService";

import DepartmentForm from "./DepartmentForm";
import { isAdmin } from "../../services/authService";

function Departments() {
    const admin = isAdmin();

    const [departments, setDepartments] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState("");
    const [showForm, setShowForm] = useState(false);
    const [successMessage, setSuccessMessage] = useState("");
    const [saveError, setSaveError] = useState("");
    const [selectedDepartment, setSelectedDepartment] = useState(null);
    const [searchTerm, setSearchTerm] = useState("");

    useEffect(() => {
        fetchDepartments();
    }, []);



    const fetchDepartments = async () => {
        try {
            setError("");
            const data = await getAllDepartments();
            setDepartments(data);
        } catch (error) {
            console.error(error);
            setError("Failed to load departments.");
        } finally {
            setLoading(false);
        }
    };

    const handleCreateDepartment = async (departmentData) => {
        try {
            setSaveError("");
            setSuccessMessage("");

            await createDepartment(departmentData);

            setShowForm(false);
            setSuccessMessage("Department created successfully.");

            await fetchDepartments();

        } catch (error) {
            console.error(error);

            setSaveError(
                error.response?.data?.message ||
                "Failed to create department."
            );
        }
    };
    const handleUpdateDepartment = async (departmentData) => {
        try {
            setSaveError("");
            setSuccessMessage("");

            await updateDepartment(
                selectedDepartment.departmentId,
                departmentData
            );

            setShowForm(false);
            setSelectedDepartment(null);

            setSuccessMessage("Department updated successfully.");

            await fetchDepartments();

        } catch (error) {
            console.error(error);

            setSaveError(
                error.response?.data?.message ||
                "Failed to update department."
            );
        }
    };
    const handleDeleteDepartment = async (id) => {

        const confirmDelete = window.confirm(
            "Are you sure you want to delete this department?"
        );

        if (!confirmDelete) {
            return;
        }

        try {
            setSaveError("");
            setSuccessMessage("");

            await deleteDepartment(id);

            setSuccessMessage("Department deleted successfully.");

            await fetchDepartments();

        } catch (error) {
            console.error(error);

            setSaveError(
                error.response?.data?.message ||
                "Failed to delete department."
            );
        }
    };

    const filteredDepartments = departments.filter((department) =>
        (department.departmentName || "")
            .toLowerCase()
            .includes(searchTerm.toLowerCase()) ||

        (department.description || "")
            .toLowerCase()
            .includes(searchTerm.toLowerCase())
    );
    if (loading) {
        return (
            <div className="text-center mt-5">
                <div className="spinner-border text-primary" role="status">
                    <span className="visually-hidden">Loading...</span>
                </div>
                <p className="mt-2">Loading departments...</p>
            </div>
        );
    }
    if (error) {
        return <p className="text-danger">{error}</p>;
    }

    return (
        <div className="department-page">

            {/* Page Header */}
            <div className="department-page-header">
                <div>
                    <h2 className="department-page-title">
                        Department Management
                    </h2>

                    <p className="department-page-subtitle">
                        Manage your organization's departments
                    </p>
                </div>

                {admin && (
                    <button
                        className="btn btn-primary"
                        onClick={() => {
                            setSelectedDepartment(null);
                            setShowForm(true);
                            setSuccessMessage("");
                            setSaveError("");
                        }}
                    >
                        + Add Department
                    </button>
                )}
            </div>


            {/* Department Summary */}
            <div className="department-summary">
                <div className="card summary-card">
                    <div className="card-body">
                        <h6 className="summary-label">
                            Total Departments
                        </h6>

                        <h3 className="summary-value">
                            {departments.length}
                        </h3>
                    </div>
                </div>
            </div>


            {successMessage && (
                <div className="alert alert-success">
                    {successMessage}
                </div>
            )}

            {saveError && (
                <div className="alert alert-danger">
                    {saveError}
                </div>
            )}

            {admin && showForm && (
                <div className="card shadow-sm mb-4">

                    <div className="card-header">
                        <h5 className="mb-0">
                            {selectedDepartment
                                ? "Edit Department"
                                : "Add New Department"}
                        </h5>
                    </div>

                    <div className="card-body">
                        <DepartmentForm
                            department={selectedDepartment}
                            onSave={
                                selectedDepartment
                                    ? handleUpdateDepartment
                                    : handleCreateDepartment
                            }
                            onCancel={() => {
                                setShowForm(false);
                                setSelectedDepartment(null);
                            }}
                        />
                    </div>

                </div>
            )}

            <div className="card department-directory-card">
                <div className="card-body">

                    <div className="department-search">
                        <input
                            type="text"
                            className="form-control"
                            placeholder="Search department name or description..."
                            value={searchTerm}
                            onChange={(e) => setSearchTerm(e.target.value)}
                        />

                        <button
                            className="btn btn-outline-secondary"
                            onClick={() => setSearchTerm("")}
                        >
                            Clear
                        </button>
                    </div>

                    <div className="table-responsive">
                        <table className="table department-table align-middle">
                            <thead className="table-dark">
                                <tr>
                                    <th>Department ID</th>
                                    <th>Department Name</th>
                                    <th>Description</th>
                                    <th>Actions</th>
                                </tr>
                            </thead>

                            <tbody>
                                {filteredDepartments.length > 0 ? (
                                    filteredDepartments.map((department) => (
                                        <tr key={department.departmentId}>
                                            <td>{department.departmentId}</td>
                                            <td>{department.departmentName}</td>
                                            <td>{department.description}</td>
                                            <td>
                                                {admin ? (
                                                    <>
                                                        <button
                                                            className="btn btn-sm btn-warning me-2"
                                                            onClick={() => {
                                                                setSelectedDepartment(department);
                                                                setShowForm(true);
                                                                setSuccessMessage("");
                                                                setSaveError("");
                                                            }}
                                                        >
                                                            Edit
                                                        </button>

                                                        <button
                                                            className="btn btn-sm btn-danger"
                                                            onClick={() =>
                                                                handleDeleteDepartment(department.departmentId)
                                                            }
                                                        >
                                                            Delete
                                                        </button>
                                                    </>
                                                ) : (
                                                    <span className="text-muted">View Only</span>
                                                )}
                                            </td>
                                        </tr>
                                    ))
                                ) : (
                                    <tr>
                                        <td colSpan="4" className="text-center py-4 text-muted">
                                            <div>
                                                <h6>No departments found</h6>
                                                <p className="mb-0">
                                                    Try another search term or add a new department.
                                                </p>
                                            </div>
                                        </td>
                                    </tr>
                                )}
                            </tbody>

                        </table>
                    </div>


                </div>
            </div>

        </div>
    );
}

export default Departments;
