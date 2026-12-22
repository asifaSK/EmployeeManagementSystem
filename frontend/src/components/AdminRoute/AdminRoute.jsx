import { Navigate, Outlet } from "react-router-dom";
import { isAdmin } from "../../services/authService";

function AdminRoute() {

    if (!isAdmin()) {
        return <Navigate to="/employees" replace />;
    }

    return <Outlet />;
}

export default AdminRoute;