import { useAuth } from "../../context/AuthContext";
import { useAcademic } from "../../context/AcademicContext";
import { LogOut } from "lucide-react";
import NotificationBell from "./NotificationBell";

export default function Topbar({ title }) {
  const { user, logout } = useAuth();
  const { current } = useAcademic();

  return (
    <header className="topbar">
      <div style={{ display: "flex", alignItems: "center", gap: 16 }}>
        <h2>{title}</h2>
        {current && (
          <span className="current-term-badge">
            {current.academicYearName} — {current.semesterName}
          </span>
        )}
      </div>
      <div className="topbar-user">
        {user?.role === "Faculty" && <NotificationBell />}
        <span>{user?.fullName} · {user?.role}</span>
        <button onClick={logout}>
          <LogOut size={16} /> Sign Out
        </button>
      </div>
    </header>
  );
}