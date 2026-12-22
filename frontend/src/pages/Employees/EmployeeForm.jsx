
import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";

import { createEmployee } from "../../services/employeeService";
import { getAllDepartments } from "../../services/departmentService";
import { getAllDesignations } from "../../services/designationService";

function EmployeeForm() {

    const navigate = useNavigate();

    const [departments, setDepartments] = useState([]);
    const [designations, setDesignations] = useState([]);

    const [dropdownLoading, setDropdownLoading] = useState(true);
    const [dropdownError, setDropdownError] = useState("");

    const [formData, setFormData] = useState({
        firstName: "",
        lastName: "",
        email: "",
        phone: "",
        dateOfBirth: "",
        gender: "",
        address: "",
        city: "",
        state: "",
        emergencyContactNumber: "",
        joiningDate: "",
        salary: "",
        departmentId: "",
        designationId: "",
        isActive: true
    });

    const [error, setError] = useState("");
    const [success, setSuccess] = useState("");
    const [loading, setLoading] = useState(false);

    // Load dropdown data
    useEffect(() => {
        loadDropdownData();
    }, []);

    const loadDropdownData = async () => {

        try {
            setDropdownLoading(true);
            setDropdownError("");

            const [departmentData, designationData] =
                await Promise.all([
                    getAllDepartments(),
                    getAllDesignations()
                ]);

            setDepartments(departmentData);
            setDesignations(designationData);

        } catch (error) {

            console.error("Dropdown loading error:", error);

            setDropdownError(
                "Failed to load departments and designations. Please try again."
            );

        } finally {
            setDropdownLoading(false);
        }
    };

    // Handle form changes
    const handleChange = (e) => {

        const { name, value, type, checked } = e.target;

        setFormData(prev => ({
            ...prev,
            [name]: type === "checkbox" ? checked : value
        }));

        setError("");
        setSuccess("");
    };

    // Validate form
    const validateForm = () => {

        if (!formData.firstName.trim()) {
            return "First name is required.";
        }

        if (!formData.lastName.trim()) {
            return "Last name is required.";
        }

        if (!formData.email.trim()) {
            return "Email is required.";
        }

        if (formData.email.length > 100) {
            return "Email cannot exceed 100 characters.";
        }

        if (!formData.joiningDate) {
            return "Joining date is required.";
        }

        const today = new Date();
        today.setHours(0, 0, 0, 0);

        const joiningDate = new Date(
            `${formData.joiningDate}T00:00:00`
        );

        if (joiningDate > today) {
            return "Joining date cannot be in the future.";
        }

        const salary = Number(formData.salary);

        if (!formData.salary || !Number.isFinite(salary) || salary <= 0) {
            return "Salary must be greater than zero.";
        }

        if (salary > 999999999) {
            return "Salary exceeds the maximum allowed amount.";
        }

        if (!formData.departmentId) {
            return "Please select a department.";
        }

        if (!formData.designationId) {
            return "Please select a designation.";
        }

        return "";
    };

    // Submit form
    const handleSubmit = async (e) => {

        e.preventDefault();

        setError("");
        setSuccess("");

        const validationError = validateForm();

        if (validationError) {
            setError(validationError);
            return;
        }

        try {

            setLoading(true);

            const employeeData = {
                ...formData,
                firstName: formData.firstName.trim(),
                lastName: formData.lastName.trim(),
                email: formData.email.trim(),
                phone: formData.phone.trim() || null,
                dateOfBirth: formData.dateOfBirth || null,
                gender: formData.gender.trim() || null,
                address: formData.address.trim() || null,
                city: formData.city.trim() || null,
                state: formData.state.trim() || null,
                emergencyContactNumber:
                    formData.emergencyContactNumber.trim() || null,
                salary: Number(formData.salary),
                departmentId: Number(formData.departmentId),
                designationId: Number(formData.designationId)
            };

            await createEmployee(employeeData);

            setSuccess("Employee added successfully!");

            setTimeout(() => {
                navigate("/employees");
            }, 1000);

        } catch (error) {

            console.error("Create employee error:", error);

            setError(
                error.response?.data?.message ||
                "Failed to add employee. Please check your details."
            );

        } finally {
            setLoading(false);
        }
    };

    return (

        <div className="container-fluid">

            <div className="d-flex justify-content-between align-items-center mb-4">

                <h2>Add New Employee</h2>

                <button
                    className="btn btn-secondary"
                    onClick={() => navigate("/employees")}
                    disabled={loading}
                >
                    Back
                </button>

            </div>

            {/* Success message */}
            {success && (
                <div className="alert alert-success">
                    {success}
                </div>
            )}

            {/* Error message */}
            {error && (
                <div className="alert alert-danger">
                    {error}
                </div>
            )}

            {/* Dropdown loading error */}
            {dropdownError && (
                <div className="alert alert-danger">
                    {dropdownError}

                    <button
                        className="btn btn-outline-danger btn-sm ms-3"
                        onClick={loadDropdownData}
                        disabled={dropdownLoading}
                    >
                        Retry
                    </button>
                </div>
            )}

            <div className="card shadow-sm">

                <div className="card-body">

                    <form onSubmit={handleSubmit} noValidate>

                        <div className="row">

                            {/* First Name */}
                            <div className="col-md-6 mb-3">

                                <label className="form-label">
                                    First Name *
                                </label>

                                <input
                                    type="text"
                                    name="firstName"
                                    className="form-control"
                                    value={formData.firstName}
                                    onChange={handleChange}
                                    maxLength="50"
                                    required
                                    disabled={loading}
                                />

                            </div>

                            {/* Last Name */}
                            <div className="col-md-6 mb-3">

                                <label className="form-label">
                                    Last Name *
                                </label>

                                <input
                                    type="text"
                                    name="lastName"
                                    className="form-control"
                                    value={formData.lastName}
                                    onChange={handleChange}
                                    maxLength="50"
                                    required
                                    disabled={loading}
                                />

                            </div>

                            {/* Email */}
                            <div className="col-md-6 mb-3">

                                <label className="form-label">
                                    Email *
                                </label>

                                <input
                                    type="email"
                                    name="email"
                                    className="form-control"
                                    value={formData.email}
                                    onChange={handleChange}
                                    maxLength="100"
                                    required
                                    disabled={loading}
                                />

                            </div>

                            {/* Phone */}
                            <div className="col-md-6 mb-3">

                                <label className="form-label">
                                    Phone
                                </label>

                                <input
                                    type="tel"
                                    name="phone"
                                    className="form-control"
                                    value={formData.phone}
                                    onChange={handleChange}
                                    maxLength="15"
                                    disabled={loading}
                                />

                            </div>
                            {/* Date of Birth */}
                            <div className="col-md-6 mb-3">
                                <label className="form-label">Date of Birth</label>
                                <input
                                    type="date"
                                    name="dateOfBirth"
                                    className="form-control"
                                    value={formData.dateOfBirth}
                                    onChange={handleChange}
                                    max={new Date().toLocaleDateString("en-CA")}
                                    disabled={loading}
                                />
                            </div>

                            {/* Gender */}
                            <div className="col-md-6 mb-3">
                                <label className="form-label">Gender</label>
                                <select
                                    name="gender"
                                    className="form-select"
                                    value={formData.gender}
                                    onChange={handleChange}
                                    disabled={loading}
                                >
                                    <option value="">Select Gender</option>
                                    <option value="Male">Male</option>
                                    <option value="Female">Female</option>
                                    <option value="Other">Other</option>
                                </select>
                            </div>

                            {/* Address */}
                            <div className="col-md-12 mb-3">
                                <label className="form-label">Address</label>
                                <textarea
                                    name="address"
                                    className="form-control"
                                    value={formData.address}
                                    onChange={handleChange}
                                    maxLength="250"
                                    rows="2"
                                    disabled={loading}
                                />
                            </div>

                            {/* City */}
                            <div className="col-md-6 mb-3">
                                <label className="form-label">City</label>
                                <input
                                    type="text"
                                    name="city"
                                    className="form-control"
                                    value={formData.city}
                                    onChange={handleChange}
                                    maxLength="100"
                                    disabled={loading}
                                />
                            </div>

                            {/* State */}
                            <div className="col-md-6 mb-3">
                                <label className="form-label">State</label>
                                <input
                                    type="text"
                                    name="state"
                                    className="form-control"
                                    value={formData.state}
                                    onChange={handleChange}
                                    maxLength="100"
                                    disabled={loading}
                                />
                            </div>

                            {/* Emergency Contact */}
                            <div className="col-md-6 mb-3">
                                <label className="form-label">Emergency Contact Number</label>
                                <input
                                    type="tel"
                                    name="emergencyContactNumber"
                                    className="form-control"
                                    value={formData.emergencyContactNumber}
                                    onChange={handleChange}
                                    maxLength="15"
                                    disabled={loading}
                                />
                            </div>
                            {/* Joining Date */}
                            <div className="col-md-6 mb-3">

                                <label className="form-label">
                                    Joining Date *
                                </label>

                                <input
                                    type="date"
                                    name="joiningDate"
                                    className="form-control"
                                    value={formData.joiningDate}
                                    onChange={handleChange}
                                    max={new Date().toLocaleDateString("en-CA")}
                                    required
                                    disabled={loading}
                                />

                            </div>

                            {/* Salary */}
                            <div className="col-md-6 mb-3">

                                <label className="form-label">
                                    Salary *
                                </label>

                                <input
                                    type="number"
                                    name="salary"
                                    className="form-control"
                                    value={formData.salary}
                                    onChange={handleChange}
                                    min="0.01"
                                    max="999999999"
                                    step="0.01"
                                    required
                                    disabled={loading}
                                />

                            </div>

                            {/* Department */}
                            <div className="col-md-6 mb-3">

                                <label className="form-label">
                                    Department *
                                </label>

                                <select
                                    name="departmentId"
                                    className="form-select"
                                    value={formData.departmentId}
                                    onChange={handleChange}
                                    required
                                    disabled={dropdownLoading || loading || !!dropdownError}
                                >

                                    <option value="">
                                        {dropdownLoading
                                            ? "Loading departments..."
                                            : "Select Department"}
                                    </option>

                                    {departments.map(department => (
                                        <option
                                            key={department.departmentId}
                                            value={department.departmentId}
                                        >
                                            {department.departmentName}
                                        </option>
                                    ))}

                                </select>

                            </div>

                            {/* Designation */}
                            <div className="col-md-6 mb-3">

                                <label className="form-label">
                                    Designation *
                                </label>

                                <select
                                    name="designationId"
                                    className="form-select"
                                    value={formData.designationId}
                                    onChange={handleChange}
                                    required
                                    disabled={dropdownLoading || loading || !!dropdownError}
                                >

                                    <option value="">
                                        {dropdownLoading
                                            ? "Loading designations..."
                                            : "Select Designation"}
                                    </option>

                                    {designations.map(designation => (
                                        <option
                                            key={designation.designationId}
                                            value={designation.designationId}
                                        >
                                            {designation.designationName}
                                        </option>
                                    ))}

                                </select>

                            </div>

                            {/* Active Status */}
                            <div className="col-12 mb-3">

                                <div className="form-check">

                                    <input
                                        type="checkbox"
                                        name="isActive"
                                        className="form-check-input"
                                        checked={formData.isActive}
                                        onChange={handleChange}
                                        disabled={loading}
                                    />

                                    <label className="form-check-label">
                                        Active Employee
                                    </label>

                                </div>

                            </div>

                        </div>

                        {/* Submit button */}
                        <button
                            type="submit"
                            className="btn btn-primary"
                            disabled={loading || dropdownLoading || !!dropdownError}
                        >

                            {loading ? (
                                <>
                                    <span className="spinner-border spinner-border-sm me-2" />
                                    Saving...
                                </>
                            ) : (
                                "Save Employee"
                            )}

                        </button>

                        <button
                            type="button"
                            className="btn btn-secondary ms-2"
                            onClick={() => navigate("/employees")}
                            disabled={loading}
                        >
                            Cancel
                        </button>

                    </form>

                </div>

            </div>

        </div>
    );
}

export default EmployeeForm;
