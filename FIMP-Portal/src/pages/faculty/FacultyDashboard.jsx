import { Routes, Route } from "react-router-dom";
import { LayoutDashboard, User, BookOpen, FileText, Upload, ClipboardCheck } from "lucide-react";
import DashboardLayout from "../../components/layout/DashboardLayout";
import FacultyOverview from "./FacultyOverview";
import FacultyProfile from "./FacultyProfile";
import TeachingInfo from "./TeachingInfo";
import Publications from "./Publications";
import PiloAssessment from "./PiloAssessment";
import Documents from "./Documents";

const navItems = [
  { to: "/faculty", label: "Dashboard", icon: LayoutDashboard, end: true },
  { to: "/faculty/profile", label: "My Profile", icon: User },
  { to: "/faculty/teaching", label: "Teaching Info", icon: BookOpen },
  { to: "/faculty/publications", label: "Publications", icon: FileText },
  { to: "/faculty/pilo", label: "PILO/CILO", icon: ClipboardCheck },
  { to: "/faculty/documents", label: "Documents", icon: Upload },
];

export default function FacultyDashboard() {
  return (
    <DashboardLayout navItems={navItems} brandLabel="FIMP" pageTitle="Faculty Dashboard">
      <Routes>
        <Route index element={<FacultyOverview />} />
        <Route path="profile" element={<FacultyProfile />} />
        <Route path="teaching" element={<TeachingInfo />} />
        <Route path="publications" element={<Publications />} />
        <Route path="pilo" element={<PiloAssessment />} />
        <Route path="documents" element={<Documents />} />
      </Routes>
    </DashboardLayout>
  );
}