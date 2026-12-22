
import { useEffect, useState } from "react";

import {
    getAllDesignations,
    createDesignation,
    updateDesignation,
    deleteDesignation
} from "../../services/designationService";

import DesignationForm from "./DesignationForm";
import { isAdmin } from "../../services/authService";

function Designations() {
    const admin = isAdmin();

    const [designations, setDesignations] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState("");
    const [showForm, setShowForm] = useState(false);
    const [successMessage, setSuccessMessage] = useState("");
    const [saveError, setSaveError] = useState("");
    const [selectedDesignation, setSelectedDesignation] = useState(null);
    const [searchTerm, setSearchTerm] = useState("");

    useEffect(() => {
        fetchDesignations();
    }, []);

    const fetchDesignations = async () => {
        try {
            setError("");
            const data = await getAllDesignations();
            setDesignations(data);
        } catch (error) {
            console.error(error);
            setError("Failed to load designations.");
        } finally {
            setLoading(false);
        }
    };

    const handleCreateDesignation = async (designationData) => {
        try {
            setSaveError("");
            setSuccessMessage("");

            await createDesignation(designationData);

            setShowForm(false);
            setSuccessMessage("Designation created successfully.");

            await fetchDesignations();

        } catch (error) {
            console.error(error);

            setSaveError(
                error.response?.data?.message ||
                "Failed to create designation."
            );
        }
    };

    const handleUpdateDesignation = async (designationData) => {
        try {
            setSaveError("");
            setSuccessMessage("");

            await updateDesignation(
                selectedDesignation.designationId,
                designationData
            );

            setShowForm(false);
            setSelectedDesignation(null);

            setSuccessMessage("Designation updated successfully.");

            await fetchDesignations();

        } catch (error) {
            console.error(error);

            setSaveError(
                error.response?.data?.message ||
                "Failed to update designation."
            );
        }
    };

    const handleDeleteDesignation = async (id) => {

        const confirmDelete = window.confirm(
            "Are you sure you want to delete this designation?"
        );

        if (!confirmDelete) {
            return;
        }

        try {
            setSaveError("");
            setSuccessMessage("");

            await deleteDesignation(id);

            setSuccessMessage("Designation deleted successfully.");

            await fetchDesignations();

        } catch (error) {
            console.error(error);

            setSaveError(
                error.response?.data?.message ||
                "Failed to delete designation."
            );
        }
    };

    const filteredDesignations = designations.filter((designation) =>
        (designation.designationName || "")
            .toLowerCase()
            .includes(searchTerm.toLowerCase())
    );

    if (loading) {
        return (
            <div className="text-center mt-5">
                <div className="spinner-border text-primary" role="status">
                    <span className="visually-hidden">Loading...</span>
                </div>
                <p className="mt-2">Loading designations...</p>
            </div>
        );
    }

    if (error) {
        return <p className="text-danger">{error}</p>;
    }

    return (
        <div className="designation-page">

            {/* Page Header */}
            <div className="designation-page-header">
                <div>
                    <h2 className="designation-page-title">
                        Designation Management
                    </h2>

                    <p className="designation-page-subtitle">
                        Manage your organization's designations
                    </p>
                </div>

                {admin && (
                    <button
                        className="btn btn-primary"
                        onClick={() => {
                            setSelectedDesignation(null);
                            setShowForm(true);
                            setSuccessMessage("");
                            setSaveError("");
                        }}
                    >
                        + Add Designation
                    </button>
                )}
            </div>

            {/* Designation Summary */}
            <div className="designation-summary">
                <div className="card summary-card">
                    <div className="card-body">
                        <h6 className="summary-label">
                            Total Designations
                        </h6>

                        <h3 className="summary-value">
                            {designations.length}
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
                            {selectedDesignation
                                ? "Edit Designation"
                                : "Add New Designation"}
                        </h5>
                    </div>

                    <div className="card-body">
                        <DesignationForm
                            designation={selectedDesignation}
                            onSave={
                                selectedDesignation
                                    ? handleUpdateDesignation
                                    : handleCreateDesignation
                            }
                            onCancel={() => {
                                setShowForm(false);
                                setSelectedDesignation(null);
                            }}
                        />
                    </div>

                </div>
            )}

            {/* Designation Directory */}
            <div className="card designation-directory-card">
                <div className="card-body">

                    <div className="designation-search">
                        <input
                            type="text"
                            className="form-control"
                            placeholder="Search designation name..."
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
                        <table className="table designation-table align-middle">

                            <thead className="table-dark">
                                <tr>
                                    <th>Designation ID</th>
                                    <th>Designation Name</th>
                                    <th>Actions</th>
                                </tr>
                            </thead>

                            <tbody>
                                {filteredDesignations.length > 0 ? (
                                    filteredDesignations.map((designation) => (
                                        <tr key={designation.designationId}>
                                            <td>{designation.designationId}</td>
                                            <td>{designation.designationName}</td>
                                            <td>
                                                {admin ? (
                                                    <>
                                                        <button
                                                            className="btn btn-sm btn-warning me-2"
                                                            onClick={() => {
                                                                setSelectedDesignation(designation);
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
                                                                handleDeleteDesignation(designation.designationId)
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
                                        <td colSpan="3" className="text-center py-4 text-muted">
                                            <div>
                                                <h6>No designations found</h6>
                                                <p className="mb-0">
                                                    Try another search term or add a new designation.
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

export default Designations;
