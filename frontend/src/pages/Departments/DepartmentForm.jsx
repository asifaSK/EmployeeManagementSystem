
import { useEffect, useState } from "react";

function DepartmentForm({ department, onSave, onCancel }) {

    const [departmentName, setDepartmentName] = useState("");
    const [description, setDescription] = useState("");
    const [errors, setErrors] = useState({});

    useEffect(() => {
        if (department) {
            setDepartmentName(department.departmentName || "");
            setDescription(department.description || "");
        }
    }, [department]);

    const handleSubmit = (e) => {
        e.preventDefault();

        const validationErrors = {};

        if (!departmentName.trim()) {
            validationErrors.departmentName = "Department name is required.";
        } else if (departmentName.trim().length > 100) {
            validationErrors.departmentName = "Maximum 100 characters allowed.";
        }

        if (description.length > 250) {
            validationErrors.description = "Maximum 250 characters allowed.";
        }

        setErrors(validationErrors);

        if (Object.keys(validationErrors).length > 0) {
            return;
        }

        onSave({
            departmentName: departmentName.trim(),
            description: description.trim()
        });
    };

    return (
        <form onSubmit={handleSubmit} className="department-form">

            <div className="mb-3">
                <label className="form-label">
                    Department Name <span className="text-danger">*</span>
                </label>

                <input
                    type="text"
                    className={`form-control ${errors.departmentName ? "is-invalid" : ""}`}
                    value={departmentName}
                    onChange={(e) => setDepartmentName(e.target.value)}
                    maxLength={100}
                    placeholder="Enter department name"
                />

                {errors.departmentName && (
                    <div className="invalid-feedback">
                        {errors.departmentName}
                    </div>
                )}
            </div>

            <div className="mb-3">
                <label className="form-label">Description</label>

                <textarea
                    className={`form-control ${errors.description ? "is-invalid" : ""}`}
                    rows="3"
                    value={description}
                    onChange={(e) => setDescription(e.target.value)}
                    maxLength={250}
                    placeholder="Enter department description"
                />

                {errors.description && (
                    <div className="invalid-feedback">
                        {errors.description}
                    </div>
                )}
            </div>

            <div className="department-form-actions">

                <button
                    type="button"
                    className="btn btn-secondary"
                    onClick={onCancel}
                >
                    Cancel
                </button>

                <button type="submit" className="btn btn-primary">
                    {department ? "Update Department" : "Save Department"}
                </button>

            </div>

        </form>
    );
}

export default DepartmentForm;
