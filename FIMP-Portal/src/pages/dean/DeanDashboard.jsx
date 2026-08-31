import { Routes, Route } from "react-router-dom";
import { LayoutDashboard, FileDown } from "lucide-react";
import DashboardLayout from "../../components/layout/DashboardLayout";
import DeanStatistics from "./DeanStatistics";
import DepartmentSummaries from "./DepartmentSummaries";

const navItems = [
  { to: "/dean", label: "Dashboard", icon: LayoutDashboard, end: true },
  { to: "/dean/summaries", label: "Department Summaries", icon: FileDown },
];

export default function DeanDashboard() {
  return (
    <DashboardLayout navItems={navItems} brandLabel="FIMP" pageTitle="Dean Dashboard">
      <Routes>
        <Route index element={<DeanStatistics />} />
        <Route path="summaries" element={<DepartmentSummaries />} />
      </Routes>
    </DashboardLayout>
  );
}