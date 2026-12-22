
import { useState } from "react";
import { NavLink } from "react-router-dom";
import { isAdmin } from "../../services/authService";

function Sidebar() {

    const [isOpen, setIsOpen] = useState(false);

    const handleNavigation = () => {
        setIsOpen(false);
    };

    return (
        <>
            {/* Mobile Menu Button */}
            <button
                className="sidebar-mobile-toggle"
                onClick={() => setIsOpen(!isOpen)}
                aria-label="Toggle navigation menu"
                aria-expanded={isOpen}
            >
                <i className={`bi ${isOpen ? "bi-x-lg" : "bi-list"}`}></i>
                Menu
            </button>

            {/* Sidebar */}
            <div className={`sidebar bg-dark text-white p-3 ${isOpen ? "sidebar-open" : ""}`}>

                <h5 className="mb-4">Menu</h5>

                <NavLink
                    to="/"
                    end
                    className="sidebar-link"
                    onClick={handleNavigation}
                >
                    <i className="bi bi-speedometer2 me-2"></i>
                    Dashboard
                </NavLink>

                <NavLink
                    to="/employees"
                    className="sidebar-link"
                    onClick={handleNavigation}
                >
                    <i className="bi bi-people me-2"></i>
                    Employees
                </NavLink>

                <NavLink
                    to="/departments"
                    className="sidebar-link"
                    onClick={handleNavigation}
                >
                    <i className="bi bi-building me-2"></i>
                    Departments
                </NavLink>

                <NavLink
                    to="/designations"
                    className="sidebar-link"
                    onClick={handleNavigation}
                >
                    <i className="bi bi-person-badge me-2"></i>
                    Designations
                </NavLink>
                <NavLink
                    to="/attendance"
                    end
                    className="sidebar-link"
                    onClick={handleNavigation}
                >
                    <i className="bi bi-calendar-check me-2"></i>
                    My Attendance
                </NavLink>
                <NavLink
                    to="/leave"
                    className="sidebar-link"
                    onClick={handleNavigation}
                >
                    <i className="bi bi-calendar2-plus me-2"></i>
                    My Leave
                </NavLink>
                {isAdmin() && (
                    <>
                        <NavLink
                            to="/attendance/manage"
                            className="sidebar-link"
                            onClick={handleNavigation}
                        >
                            <i className="bi bi-calendar2-week me-2"></i>
                            Attendance Management
                        </NavLink>
                        <NavLink
                            to="/admin/leave"
                            className="sidebar-link"
                            onClick={handleNavigation}
                        >
                            <i className="bi bi-calendar2-check me-2"></i>
                            Leave Management
                        </NavLink>
                        <NavLink
                            to="/employees/history"
                            className="sidebar-link"
                            onClick={handleNavigation}
                        >
                            <i className="bi bi-clock-history me-2"></i>
                            Employee History
                        </NavLink>
                    </>
                )}
            </div>
        </>
    );
}

export default Sidebar;
