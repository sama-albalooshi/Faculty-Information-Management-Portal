import { BrowserRouter, Routes, Route, Navigate } from "react-router-dom";
import { AuthProvider } from "./context/AuthContext";
import { AcademicProvider } from "./context/AcademicContext";
import ProtectedRoute from "./routes/ProtectedRoute";

import Login from "./pages/auth/Login";
import Unauthorized from "./pages/auth/Unauthorized";
import FacultyDashboard from "./pages/faculty/FacultyDashboard";
import AdminDashboard from "./pages/admin/AdminDashboard";
import DeanDashboard from "./pages/dean/DeanDashboard";

import "./styles/theme.css";

function App() {
  return (
    <AuthProvider>
      <AcademicProvider>
        <BrowserRouter>
          <Routes>
            <Route path="/" element={<Navigate to="/login" replace />} />
            <Route path="/login" element={<Login />} />
            <Route path="/unauthorized" element={<Unauthorized />} />

            <Route
              path="/faculty/*"
              element={
                <ProtectedRoute allowedRoles={["Faculty"]}>
                  <FacultyDashboard />
                </ProtectedRoute>
              }
            />
            <Route
              path="/admin/*"
              element={
                <ProtectedRoute allowedRoles={["Administrator"]}>
                  <AdminDashboard />
                </ProtectedRoute>
              }
            />
            <Route
              path="/dean/*"
              element={
                <ProtectedRoute allowedRoles={["Dean"]}>
                  <DeanDashboard />
                </ProtectedRoute>
              }
            />
          </Routes>
        </BrowserRouter>
      </AcademicProvider>
    </AuthProvider>
  );
}

export default App;