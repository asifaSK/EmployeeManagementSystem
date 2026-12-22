import { Routes, Route, useLocation } from "react-router-dom";

import Navbar from "./components/Navbar/Navbar";
import Sidebar from "./components/Sidebar/Sidebar";

import Dashboard from "./pages/Dashboard/Dashboard";
import Employees from "./pages/Employees/Employees";
import Departments from "./pages/Departments/Departments";
import Designations from "./pages/Designations/Designations";
import EmployeeForm from "./pages/Employees/EmployeeForm";
import EditEmployee from "./pages/Employees/EditEmployee";

import Login from "./auth/Login";
import ProtectedRoute from "./components/ProtectedRoute/ProtectedRoute";
import AdminRoute from "./components/AdminRoute/AdminRoute";

import "./App.css";
import Attendance from "./pages/Attendance/Attendance";
import AdminAttendance from "./pages/Attendance/AdminAttendance";
import Leave from "./pages/Leave/Leave";
import AdminLeave from "./pages/Leave/AdminLeave";
import EmployeeHistory from "./pages/EmployeeHistory/EmployeeHistory";

function App() {

    const location = useLocation();

    const isLoginPage = location.pathname === "/login";

    return (
        <>
            {!isLoginPage && <Navbar />}

            <div className={isLoginPage ? "" : "app-container"}>

                {!isLoginPage && <Sidebar />}

                <main className={isLoginPage ? "" : "main-content"}>

                    <Routes>
                        {/* Public Route */}
                        <Route path="/login" element={<Login />} />

                        {/* All logged-in users */}
                        <Route element={<ProtectedRoute />}>
                            <Route path="/" element={<Dashboard />} />
                            <Route path="/test" element={<h1>Routing is Working!</h1>} />
                            <Route path="/employees" element={<Employees />} />
                            <Route path="/departments" element={<Departments />} />
                            <Route path="/designations" element={<Designations />} />

                            {/* Attendance for all logged-in users */}
                            <Route path="/attendance" element={<Attendance />} />
                            <Route path="/leave" element={<Leave />} />

                            {/* Admin-only routes */}
                            <Route element={<AdminRoute />}>
                                <Route path="/employees/add" element={<EmployeeForm />} />
                                <Route path="/employees/edit/:id" element={<EditEmployee />} />
                                <Route path="/attendance/manage" element={<AdminAttendance />} />
                                <Route path="/admin/leave" element={<AdminLeave />} />
                                <Route path="/employees/history" element={<EmployeeHistory />}
                                />
                            </Route>
                        </Route>
                    </Routes>

                </main>

            </div>
        </>
    );
}

export default App;