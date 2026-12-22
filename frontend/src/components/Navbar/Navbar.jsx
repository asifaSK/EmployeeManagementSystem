import { Link, useNavigate } from "react-router-dom";

function Navbar() {

    const navigate = useNavigate();

    const user = JSON.parse(localStorage.getItem("user") || "null");

    const handleLogout = () => {

        localStorage.removeItem("token");
        localStorage.removeItem("user");

        navigate("/login", { replace: true });
    };

    return (
        <nav className="navbar navbar-dark bg-primary px-3 px-md-4 app-navbar">

            <Link to="/" className="navbar-brand fw-bold mb-0">
                Employee Management System
            </Link>

            <div className="d-flex align-items-center gap-3">

                <span className="text-white admin-panel">
                    <i className="bi bi-person-circle me-2"></i>
                    {user?.fullName || "User"}
                </span>

                <button
                    type="button"
                    className="btn btn-outline-light btn-sm"
                    onClick={handleLogout}
                >
                    <i className="bi bi-box-arrow-right me-1"></i>
                    Logout
                </button>

            </div>

        </nav>
    );
}

export default Navbar;