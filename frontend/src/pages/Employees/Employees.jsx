import { useEffect, useState, useCallback } from "react";
import { useNavigate } from "react-router-dom";

import { searchEmployees, deleteEmployee, exportEmployeesToExcel, exportEmployeesToPdf } from "../../services/employeeService";
import { getAllDepartments } from "../../services/departmentService";
import Toast from "../../components/Toast/Toast";
import { isAdmin } from "../../services/authService";

function Employees() {

    const navigate = useNavigate();

    const admin = isAdmin();

    const [employees, setEmployees] = useState([]);
    const [departments, setDepartments] = useState([]);

    const [searchTerm, setSearchTerm] = useState("");
    const [debouncedSearchTerm, setDebouncedSearchTerm] = useState("");
    const [departmentId, setDepartmentId] = useState("");
    const [isActive, setIsActive] = useState("");

    const [sortBy, setSortBy] = useState("employeeId");
    const [sortOrder, setSortOrder] = useState("asc");

    const [pageNumber, setPageNumber] = useState(1);
    const [pageSize] = useState(5);

    const [totalPages, setTotalPages] = useState(0);
    const [totalRecords, setTotalRecords] = useState(0);

    const [loading, setLoading] = useState(true);
    const [error, setError] = useState("");
    const [summary, setSummary] = useState({
        totalEmployees: 0,
        activeEmployees: 0,
        inactiveEmployees: 0,
        totalDepartments: 0
    });
    const [toast, setToast] = useState({
        message: "",
        type: "success"
    });

    const showToast = useCallback((message, type = "success") => {
        setToast({ message, type });
    }, []);

    const closeToast = useCallback(() => {
        setToast({ message: "", type: "success" });
    }, []);

    useEffect(() => {
        loadDepartments();
        fetchSummary();
    }, []);
    // Debounce employee search
    useEffect(() => {

        const timer = setTimeout(() => {
            setDebouncedSearchTerm(searchTerm);
        }, 500);

        return () => clearTimeout(timer);

    }, [searchTerm]);
    useEffect(() => {
        fetchEmployees();
    }, [debouncedSearchTerm, departmentId, isActive, sortBy, sortOrder, pageNumber]);

    const loadDepartments = async () => {
        try {
            const data = await getAllDepartments();

            setDepartments(data);

            setSummary(prev => ({
                ...prev,
                totalDepartments: data.length
            }));

        } catch (error) {
            console.error(error);
            setError("Failed to load departments.");
        }
    };
    const fetchSummary = async () => {
        try {
            const baseParams = {
                searchTerm: "",
                sortBy: "employeeId",
                sortOrder: "asc",
                pageNumber: 1,
                pageSize: 1
            };

            const [allData, activeData, inactiveData] = await Promise.all([
                searchEmployees({
                    ...baseParams
                }),

                searchEmployees({
                    ...baseParams,
                    isActive: true
                }),

                searchEmployees({
                    ...baseParams,
                    isActive: false
                })
            ]);

            setSummary(prev => ({
                ...prev,
                totalEmployees: allData.totalRecords,
                activeEmployees: activeData.totalRecords,
                inactiveEmployees: inactiveData.totalRecords
            }));

        } catch (error) {
            console.error("Failed to load employee summary:", error);
        }
    };

    const fetchEmployees = async () => {
        try {
            setLoading(true);
            setError("");

            const params = {
                searchTerm: debouncedSearchTerm,
                departmentId: departmentId || undefined,
                isActive: isActive === "" ? undefined : isActive === "true",
                sortBy,
                sortOrder,
                pageNumber,
                pageSize
            };

            const data = await searchEmployees(params);

            setEmployees(data.data);
            setTotalPages(data.totalPages);
            setTotalRecords(data.totalRecords);

        } catch (error) {
            console.error(error);
            setError("Failed to load employees.");
        } finally {
            setLoading(false);
        }
    };

    const handleDelete = async (id) => {
        console.log("Delete clicked. Employee ID:", id);

        const confirmDelete = window.confirm(
            "Are you sure you want to delete this employee?"
        );

        if (!confirmDelete) return;

        try {
            console.log("Calling delete API...");

            await deleteEmployee(id);

            console.log("Delete API successful.");

            showToast("Employee deleted successfully!", "success");

            await fetchEmployees();
            await fetchSummary();

        } catch (error) {
            console.error("Delete API failed:", error);

            showToast(
                error.response?.data?.message ||
                "Unable to delete employee. Please try again.",
                "error"
            );
        }
    };

    const handleFilterChange = (setter, value) => {
        setter(value);
        setPageNumber(1);
    };
    const handleClearFilters = () => {

        setSearchTerm("");
        setDebouncedSearchTerm("");

        setDepartmentId("");
        setIsActive("");

        setSortBy("employeeId");
        setSortOrder("asc");

        setPageNumber(1);

    };

    return (
        <div className="container-fluid employee-page">
            <Toast
                message={toast.message}
                type={toast.type}
                onClose={closeToast}
            />

            {/* Employee Summary Cards */}

            <div className="row g-4 mb-4">

                {/* Total Employees */}
                <div className="col-12 col-sm-6 col-xl-3">
                    <div className="card summary-card total-card h-100">
                        <div className="card-body">
                            <div className="summary-card-content">
                                <div>
                                    <p className="summary-label">
                                        Total Employees
                                    </p>

                                    <h3 className="summary-value text-primary">
                                        {summary.totalEmployees}
                                    </h3>

                                    <small className="text-muted">
                                        All employees
                                    </small>
                                </div>

                                <div className="summary-icon total-icon">
                                    <i className="bi bi-people-fill"></i>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                {/* Active Employees */}
                <div className="col-12 col-sm-6 col-xl-3">
                    <div className="card summary-card active-card h-100">
                        <div className="card-body">
                            <div className="summary-card-content">
                                <div>
                                    <p className="summary-label">
                                        Active Employees
                                    </p>

                                    <h3 className="summary-value text-success">
                                        {summary.activeEmployees}
                                    </h3>

                                    <small className="text-muted">
                                        Currently active
                                    </small>
                                </div>

                                <div className="summary-icon active-icon">
                                    <i className="bi bi-person-check-fill"></i>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                {/* Inactive Employees */}
                <div className="col-12 col-sm-6 col-xl-3">
                    <div className="card summary-card inactive-card h-100">
                        <div className="card-body">
                            <div className="summary-card-content">
                                <div>
                                    <p className="summary-label">
                                        Inactive Employees
                                    </p>

                                    <h3 className="summary-value text-danger">
                                        {summary.inactiveEmployees}
                                    </h3>

                                    <small className="text-muted">
                                        Currently inactive
                                    </small>
                                </div>

                                <div className="summary-icon inactive-icon">
                                    <i className="bi bi-person-x-fill"></i>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                {/* Total Departments */}
                <div className="col-12 col-sm-6 col-xl-3">
                    <div className="card summary-card department-card h-100">
                        <div className="card-body">
                            <div className="summary-card-content">
                                <div>
                                    <p className="summary-label">
                                        Total Departments
                                    </p>

                                    <h3 className="summary-value text-warning">
                                        {summary.totalDepartments}
                                    </h3>

                                    <small className="text-muted">
                                        Available departments
                                    </small>
                                </div>

                                <div className="summary-icon department-icon">
                                    <i className="bi bi-building"></i>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

            </div>

            <div className="employee-page-header">
                <div>
                    <h2>Employee Management</h2>
                    <p className="text-muted mb-0">
                        Manage, search and track your employee records.
                    </p>
                </div>

                {admin && (
                    <div className="d-flex gap-2">
                        <button
                            className="btn btn-success"
                            onClick={exportEmployeesToExcel}
                        >
                            <i className="bi bi-file-earmark-excel me-2"></i>
                            Export Excel
                        </button>
                        <button
                            className="btn btn-danger"
                            onClick={exportEmployeesToPdf}
                        >
                            <i className="bi bi-file-earmark-pdf me-2"></i>
                            Export PDF
                        </button>
                        <button
                            className="btn btn-primary employee-add-button"
                            onClick={() => navigate("/employees/add")}
                        >
                            <i className="bi bi-plus-lg me-2"></i>
                            Add Employee
                        </button>
                    </div>
                )}
            </div>

            <div className="card shadow-sm border-0 mb-4">


                {/* Search and Filters */}

                <div className="card shadow-sm border-0 employee-filter-card mb-4">

                    <div className="card-body p-4">

                        {/* Filter Header */}

                        <div className="filter-header">

                            <div>
                                <h5 className="fw-bold mb-1">
                                    <i className="bi bi-funnel me-2 text-primary"></i>
                                    Search & Filters
                                </h5>

                                <small className="text-muted">
                                    Find employees using different filters
                                </small>
                            </div>

                            <button
                                type="button"
                                className="btn btn-outline-secondary btn-sm clear-filter-btn"
                                onClick={handleClearFilters}
                            >
                                <i className="bi bi-arrow-counterclockwise me-1"></i>
                                Clear All
                            </button>

                        </div>

                        <hr />

                        <div className="row g-3">

                            {/* Employee Search */}

                            <div className="col-12 col-lg-4">

                                <label className="form-label fw-semibold">
                                    Search Employee
                                </label>

                                <div className="input-group filter-input-group">

                                    <span className="input-group-text">
                                        <i className="bi bi-search"></i>
                                    </span>

                                    <input
                                        type="text"
                                        className="form-control"
                                        placeholder="Search name or email..."
                                        value={searchTerm}
                                        onChange={(e) =>
                                            handleFilterChange(
                                                setSearchTerm,
                                                e.target.value
                                            )
                                        }
                                    />

                                </div>

                            </div>

                            {/* Department Filter */}

                            <div className="col-12 col-sm-6 col-lg-2">

                                <label className="form-label fw-semibold">
                                    Department
                                </label>

                                <select
                                    className="form-select"
                                    value={departmentId}
                                    onChange={(e) =>
                                        handleFilterChange(
                                            setDepartmentId,
                                            e.target.value
                                        )
                                    }
                                >

                                    <option value="">All Departments</option>

                                    {departments.map((department) => (
                                        <option
                                            key={department.departmentId}
                                            value={department.departmentId}
                                        >
                                            {department.departmentName}
                                        </option>
                                    ))}

                                </select>

                            </div>

                            {/* Status Filter */}

                            <div className="col-12 col-sm-6 col-lg-2">

                                <label className="form-label fw-semibold">
                                    Status
                                </label>

                                <select
                                    className="form-select"
                                    value={isActive}
                                    onChange={(e) =>
                                        handleFilterChange(
                                            setIsActive,
                                            e.target.value
                                        )
                                    }
                                >

                                    <option value="">All Status</option>
                                    <option value="true">Active</option>
                                    <option value="false">Inactive</option>

                                </select>

                            </div>

                            {/* Sort By */}

                            <div className="col-12 col-sm-6 col-lg-2">

                                <label className="form-label fw-semibold">
                                    Sort By
                                </label>

                                <select
                                    className="form-select"
                                    value={sortBy}
                                    onChange={(e) =>
                                        handleFilterChange(
                                            setSortBy,
                                            e.target.value
                                        )
                                    }
                                >

                                    <option value="employeeId">Employee ID</option>
                                    <option value="firstName">First Name</option>
                                    <option value="salary">Salary</option>
                                    <option value="joiningDate">Joining Date</option>

                                </select>

                            </div>

                            {/* Sort Order */}

                            <div className="col-12 col-sm-6 col-lg-2">

                                <label className="form-label fw-semibold">
                                    Sort Order
                                </label>

                                <select
                                    className="form-select"
                                    value={sortOrder}
                                    onChange={(e) =>
                                        handleFilterChange(
                                            setSortOrder,
                                            e.target.value
                                        )
                                    }
                                >

                                    <option value="asc">Ascending</option>
                                    <option value="desc">Descending</option>

                                </select>

                            </div>

                        </div>

                    </div>

                </div>


            </div>

            {/* Employee Table */}

            <div className="card shadow-sm employee-directory-card">

                <div className="card-body p-4">

                    {/* Table Header */}

                    <div className="employee-directory-header">
                        <div>
                            <h5 className="fw-bold mb-1">Employee Directory</h5>
                            <small className="text-muted">
                                View and manage all employee records
                            </small>
                        </div>

                        <span className="badge rounded-pill px-3 py-2 employee-directory-count">
                            {totalRecords} Employees
                        </span>
                    </div>

                    <hr />

                    {error && (
                        <div className="alert alert-danger employee-error" role="alert">
                            <i className="bi bi-exclamation-triangle-fill me-2"></i>
                            {error}
                        </div>
                    )}

                    {loading ? (

                        <div className="employee-loading">
                            <div className="spinner-border text-primary" role="status">
                                <span className="visually-hidden">Loading...</span>
                            </div>
                            <p className="text-muted mt-3 mb-0">
                                Loading employee records...
                            </p>
                        </div>

                    ) : (

                        <>

                            <div className="table-responsive">

                                <table className="table table-hover align-middle employee-table">

                                    <thead className="table-light">

                                        <tr>
                                            <th>ID</th>
                                            <th>Employee</th>
                                            <th>Phone</th>
                                            <th>Department</th>
                                            <th>Designation</th>
                                            <th>Salary</th>
                                            <th>Status</th>
                                            <th className="text-center">Actions</th>
                                        </tr>

                                    </thead>

                                    <tbody>

                                        {employees.length > 0 ? (

                                            employees.map((employee) => (

                                                <tr key={employee.employeeId}>

                                                    <td className="fw-semibold">
                                                        #{employee.employeeId}
                                                    </td>

                                                    <td>
                                                        <div className="employee-name">
                                                            {employee.firstName} {employee.lastName}
                                                        </div>

                                                        <small className="employee-email">
                                                            {employee.email}
                                                        </small>
                                                    </td>

                                                    <td>
                                                        {employee.phone || "-"}
                                                    </td>

                                                    <td>
                                                        {employee.departmentName || "-"}
                                                    </td>

                                                    <td>
                                                        {employee.designationName || "-"}
                                                    </td>

                                                    <td className="fw-semibold">
                                                        {Number(employee.salary).toLocaleString(
                                                            "en-IN",
                                                            {
                                                                style: "currency",
                                                                currency: "INR"
                                                            }
                                                        )}
                                                    </td>

                                                    <td>

                                                        <span
                                                            className={`badge ${employee.isActive
                                                                ? "bg-success-subtle text-success"
                                                                : "bg-danger-subtle text-danger"
                                                                }`}
                                                        >
                                                            {employee.isActive
                                                                ? "Active"
                                                                : "Inactive"}
                                                        </span>

                                                    </td>

                                                    <td className="text-center">
                                                        <div className="employee-actions">
                                                            {admin && (
                                                                <>
                                                                    <button
                                                                        className="btn btn-outline-primary btn-sm me-2"
                                                                        onClick={() =>
                                                                            navigate(`/employees/edit/${employee.employeeId}`)
                                                                        }
                                                                    >
                                                                        <i className="bi bi-pencil-square"></i>
                                                                        <span className="ms-1">Edit</span>
                                                                    </button>

                                                                    <button
                                                                        className="btn btn-outline-danger btn-sm"
                                                                        onClick={() =>
                                                                            handleDelete(employee.employeeId)
                                                                        }
                                                                    >
                                                                        <i className="bi bi-trash"></i>
                                                                        <span className="ms-1">Delete</span>
                                                                    </button>
                                                                </>
                                                            )}

                                                            {!admin && (
                                                                <span className="text-muted">View Only</span>
                                                            )}

                                                        </div>



                                                    </td>

                                                </tr>

                                            ))

                                        ) : (

                                            <tr>
                                                <td colSpan="8">
                                                    <div className="employee-empty-state">
                                                        <i className="bi bi-people"></i>
                                                        <h6>No employees found</h6>
                                                        <p>
                                                            Try changing your search or filter criteria.
                                                        </p>
                                                    </div>
                                                </td>
                                            </tr>

                                        )}

                                    </tbody>

                                </table>

                            </div>

                            {/* Pagination */}

                            <div className="d-flex justify-content-between align-items-center mt-3 flex-wrap gap-3">

                                <div className="text-muted small">

                                    Showing {employees.length} of {totalRecords} employees

                                </div>

                                <div className="d-flex align-items-center gap-3">

                                    <button
                                        className="btn btn-outline-secondary btn-sm"
                                        disabled={pageNumber <= 1}
                                        onClick={() =>
                                            setPageNumber(prev => prev - 1)
                                        }
                                    >
                                        <i className="bi bi-chevron-left"></i>
                                        Previous
                                    </button>

                                    <span className="small fw-semibold">
                                        Page {pageNumber} of {totalPages || 1}
                                    </span>

                                    <button
                                        className="btn btn-outline-secondary btn-sm"
                                        disabled={
                                            pageNumber >= totalPages ||
                                            totalPages === 0
                                        }
                                        onClick={() =>
                                            setPageNumber(prev => prev + 1)
                                        }
                                    >
                                        Next
                                        <i className="bi bi-chevron-right ms-1"></i>
                                    </button>

                                </div>

                            </div>

                        </>

                    )}

                </div>

            </div>


        </div>
    );
}

export default Employees;