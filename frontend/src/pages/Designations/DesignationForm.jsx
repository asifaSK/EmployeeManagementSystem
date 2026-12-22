
import { useEffect, useState } from "react";

function DesignationForm({ designation, onSave, onCancel }) {

    const [designationName, setDesignationName] = useState("");
    const [errors, setErrors] = useState({});

    useEffect(() => {
        if (designation) {
            setDesignationName(designation.designationName || "");
        } else {
            setDesignationName("");
        }

        setErrors({});
    }, [designation]);

    const handleSubmit = (e) => {
        e.preventDefault();

        const validationErrors = {};

        if (!designationName.trim()) {
            validationErrors.designationName =
                "Designation name is required.";
        } else if (designationName.trim().length > 100) {
            validationErrors.designationName =
                "Maximum 100 characters allowed.";
        }

        setErrors(validationErrors);

        if (Object.keys(validationErrors).length > 0) {
            return;
        }

        onSave({
            designationName: designationName.trim()
        });
    };

    return (
        <form onSubmit={handleSubmit} className="designation-form">

            <div className="mb-3">
                <label className="form-label">
                    Designation Name <span className="text-danger">*</span>
                </label>

                <input
                    type="text"
                    className={`form-control ${
                        errors.designationName ? "is-invalid" : ""
                    }`}
                    placeholder="Enter designation name"
                    value={designationName}
                    maxLength={100}
                    onChange={(e) => setDesignationName(e.target.value)}
                />

                {errors.designationName && (
                    <div className="invalid-feedback">
                        {errors.designationName}
                    </div>
                )}
            </div>

            <div className="designation-form-actions">

                <button
                    type="button"
                    className="btn btn-secondary"
                    onClick={onCancel}
                >
                    Cancel
                </button>

                <button type="submit" className="btn btn-primary">
                    {designation ? "Update Designation" : "Save Designation"}
                </button>

            </div>

        </form>
    );
}

export default DesignationForm;
