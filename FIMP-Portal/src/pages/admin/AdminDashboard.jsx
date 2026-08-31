import { Routes, Route } from "react-router-dom";
import { LayoutDashboard, Users, FileBarChart, Bell } from "lucide-react";
import DashboardLayout from "../../components/layout/DashboardLayout";
import AdminOverview from "./AdminOverview";
import FacultyRecords from "./FacultyRecords";
import Reports from "./Reports";
import Reminders from "./Reminders";

const navItems = [
  { to: "/admin", label: "Dashboard", icon: LayoutDashboard, end: true },
  { to: "/admin/faculty", label: "Faculty Records", icon: Users },
  { to: "/admin/reports", label: "Reports", icon: FileBarChart },
  { to: "/admin/reminders", label: "Reminders", icon: Bell },
];

export default function AdminDashboard() {
  return (
    <DashboardLayout navItems={navItems} brandLabel="FIMP" pageTitle="Administrator Dashboard">
      <Routes>
        <Route index element={<AdminOverview />} />
        <Route path="faculty" element={<FacultyRecords />} />
        <Route path="reports" element={<Reports />} />
        <Route path="reminders" element={<Reminders />} />
      </Routes>
    </DashboardLayout>
  );
}