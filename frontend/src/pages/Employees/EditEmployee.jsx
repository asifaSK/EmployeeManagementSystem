import { useEffect, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";

import {
    getEmployeeById,
    updateEmployee,
    uploadEmployeePhoto
} from "../../services/employeeService";


import { getAllDepartments } from "../../services/departmentService";
import { getAllDesignations } from "../../services/designationService";

function EditEmployee() {

    const { id } = useParams();
    const navigate = useNavigate();

    const [departments, setDepartments] = useState([]);
    const [designations, setDesignations] = useState([]);

    const [formData, setFormData] = useState({
        firstName: "",
        lastName: "",
        email: "",
        phone: "",
        joiningDate: "",
        salary: "",
        departmentId: "",
        designationId: "",
        isActive: true
    });

    const [loading, setLoading] = useState(true);
    const [dropdownLoading, setDropdownLoading] = useState(true);
    const [saving, setSaving] = useState(false);
    const [profilePhotoPath, setProfilePhotoPath] = useState("");
    const [selectedPhoto, setSelectedPhoto] = useState(null);
    const [photoUploading, setPhotoUploading] = useState(false);

    const [error, setError] = useState("");
    const [success, setSuccess] = useState("");

    // Load employee and dropdown data
    useEffect(() => {

        const loadEmployeeData = async () => {

            try {

                setLoading(true);
                setDropdownLoading(true);
                setError("");

                const [employee, departmentData, designationData] =
                    await Promise.all([
                        getEmployeeById(id),
                        getAllDepartments(),
                        getAllDesignations()
                    ]);

                setDepartments(departmentData);
                setDesignations(designationData);

                setFormData({
                    firstName: employee.firstName ?? "",
                    lastName: employee.lastName ?? "",
                    email: employee.email ?? "",
                    phone: employee.phone ?? "",
                    dateOfBirth: employee.dateOfBirth
                        ? employee.dateOfBirth.substring(0, 10)
                        : "",
                    gender: employee.gender ?? "",
                    address: employee.address ?? "",
                    city: employee.city ?? "",
                    state: employee.state ?? "",
                    emergencyContactNumber: employee.emergencyContactNumber ?? "",
                    joiningDate: employee.joiningDate
                        ? employee.joiningDate.substring(0, 10)
                        : "",
                    salary: employee.salary ?? "",
                    departmentId: employee.departmentId ?? "",
                    designationId: employee.designationId ?? "",
                    isActive: employee.isActive
                });
                setProfilePhotoPath(employee.profilePhotoPath ?? "");

            } catch (error) {

                console.error("Failed to load employee:", error);

                setError(
                    error.response?.data?.message ||
                    "Failed to load employee details."
                );

            } finally {

                setLoading(false);
                setDropdownLoading(false);

            }
        };

        loadEmployeeData();

    }, [id]);

    // Handle input changes
    const handleChange = (e) => {

        const { name, value, type, checked } = e.target;

        setFormData(prev => ({
            ...prev,
            [name]: type === "checkbox" ? checked : value
        }));

        setError("");
        setSuccess("");
    };

    // Frontend validation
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

        if (formData.firstName.trim().length > 50) {
            return "First name cannot exceed 50 characters.";
        }

        if (formData.lastName.trim().length > 50) {
            return "Last name cannot exceed 50 characters.";
        }

        if (formData.email.trim().length > 100) {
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

        if (
            !formData.salary ||
            !Number.isFinite(salary) ||
            salary <= 0
        ) {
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
    // Submit updated employee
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

            setSaving(true);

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

            await updateEmployee(id, employeeData);

            setSuccess("Employee updated successfully!");

            setTimeout(() => {
                navigate("/employees");
            }, 1000);

        } catch (error) {

            console.error("Employee update error:", error);

            const responseData = error.response?.data;

            if (responseData?.errors) {

                const validationMessages = Object.values(
                    responseData.errors
                ).flat();

                setError(validationMessages.join(" "));

            } else {

                setError(
                    responseData?.message ||
                    responseData?.title ||
                    "Failed to update employee."
                );

            }

        } finally {

            setSaving(false);

        }
    };
    // Upload employee profile photo
    const handlePhotoUpload = async () => {

        if (!selectedPhoto) {
            setError("Please select a photo first.");
            return;
        }

        if (selectedPhoto.size > 2 * 1024 * 1024) {
            setError("Photo size cannot exceed 2 MB.");
            return;
        }

        try {

            setPhotoUploading(true);
            setError("");
            setSuccess("");

            const response = await uploadEmployeePhoto(id, selectedPhoto);

            setProfilePhotoPath(response.photoPath);
            setSelectedPhoto(null);

            setSuccess("Profile photo uploaded successfully!");

        } catch (error) {

            console.error("Photo upload error:", error);

            setError(
                error.response?.data?.message ||
                "Failed to upload profile photo."
            );

        } finally {

            setPhotoUploading(false);

        }
    };

    // Loading screen
    if (loading) {

        return (
            <div className="text-center mt-5">

                <div
                    className="spinner-border text-primary"
                    role="status"
                />

                <p className="mt-2">
                    Loading employee details...
                </p>

            </div>
        );
    }
    return (

        <div className="container-fluid">

            <div className="d-flex justify-content-between align-items-center mb-4">

                <h2>Edit Employee</h2>

                <button
                    className="btn btn-secondary"
                    onClick={() => navigate("/employees")}
                    disabled={saving}
                >
                    Back
                </button>

            </div>

            {/* Success notification */}
            {success && (
                <div className="alert alert-success">
                    {success}
                </div>
            )}

            {/* Error notification */}
            {error && (
                <div className="alert alert-danger">
                    {error}
                </div>
            )}

            <div className="card shadow-sm">

                <div className="card-body">

                    <form onSubmit={handleSubmit} noValidate>
                        {/* Employee Profile Photo */}
                        <div className="mb-4">

                            <label className="form-label fw-bold">
                                Profile Photo
                            </label>

                            {profilePhotoPath && (
                                <div className="mb-3">
                                    <img
                                        src={`https://localhost:7208${profilePhotoPath}`}
                                        alt="Employee Profile"
                                        style={{
                                            width: "120px",
                                            height: "120px",
                                            objectFit: "cover",
                                            borderRadius: "50%"
                                        }}
                                    />
                                </div>
                            )}

                            <input
                                type="file"
                                className="form-control"
                                accept=".jpg,.jpeg,.png"
                                onChange={(e) => {
                                    setSelectedPhoto(e.target.files[0] || null);
                                }}
                                disabled={photoUploading}
                            />

                            <small className="text-muted">
                                Accepted formats: JPG, JPEG, PNG. Maximum size: 2 MB.
                            </small>

                        </div>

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
                                    disabled={saving}
                                    required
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
                                    disabled={saving}
                                    required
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
                                    disabled={saving}
                                    required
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
                                    disabled={saving}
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
                                    disabled={saving}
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
                                    disabled={saving}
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
                                    disabled={saving}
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
                                    disabled={saving}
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
                                    disabled={saving}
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
                                    disabled={saving}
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
                                    disabled={saving}
                                    required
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
                                    disabled={saving}
                                    required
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
                                    disabled={dropdownLoading || saving}
                                    required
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
                                    disabled={dropdownLoading || saving}
                                    required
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
                                        disabled={saving}
                                    />

                                    <label className="form-check-label">
                                        Active Employee
                                    </label>

                                </div>

                            </div>

                        </div>
                        <button
                            type="button"
                            className="btn btn-outline-primary mt-2"
                            onClick={handlePhotoUpload}
                            disabled={!selectedPhoto || photoUploading}
                        >
                            {photoUploading ? (
                                <>
                                    <span className="spinner-border spinner-border-sm me-2" />
                                    Uploading...
                                </>
                            ) : (
                                "Upload Photo"
                            )}
                        </button>
                        {/* Update button */}
                        <button
                            type="submit"
                            className="btn btn-primary"
                            disabled={saving || dropdownLoading}
                        >

                            {saving ? (
                                <>
                                    <span className="spinner-border spinner-border-sm me-2" />
                                    Updating...
                                </>
                            ) : (
                                "Update Employee"
                            )}

                        </button>

                        {/* Cancel button */}
                        <button
                            type="button"
                            className="btn btn-secondary ms-2"
                            onClick={() => navigate("/employees")}
                            disabled={saving}
                        >
                            Cancel
                        </button>

                    </form>

                </div>

            </div>

        </div>
    );
}

export default EditEmployee;