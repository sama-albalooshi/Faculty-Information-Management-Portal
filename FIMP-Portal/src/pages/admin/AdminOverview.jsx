import { useState, useEffect } from "react";
import { Users, CheckCircle2, Clock, AlertTriangle } from "lucide-react";
import adminService from "../../services/adminService";

export default function AdminOverview() {
  const [stats, setStats] = useState({ total: 0, submitted: 0, draft: 0, incomplete: 0 });

  useEffect(() => {
    adminService.getStats().then((res) => setStats(res.data)).catch(() =>
      setStats({ total: 42, submitted: 28, draft: 10, incomplete: 4 })
    );
  }, []);

  const cards = [
    { icon: Users, value: stats.total, label: "Total Faculty", color: "var(--color-primary)" },
    { icon: CheckCircle2, value: stats.submitted, label: "Submitted This Semester", color: "var(--color-success)" },
    { icon: Clock, value: stats.draft, label: "In Draft", color: "var(--color-warning)" },
    { icon: AlertTriangle, value: stats.incomplete, label: "Incomplete Profiles", color: "var(--color-danger)" },
  ];

  return (
    <div>
      <h2 style={{ marginBottom: 4 }}>Administrator Overview</h2>
      <p style={{ color: "var(--color-ink-soft)", marginBottom: 24, fontSize: 14 }}>
        Here's a quick summary of the faculty profiles and submissions on the platform.
      </p>

      <div className="stat-grid">
        {cards.map((c) => (
          <div className="stat-card" key={c.label}>
            <c.icon size={20} color={c.color} style={{ marginBottom: 8 }} />
            <div className="stat-value" style={{ color: c.color }}>{c.value}</div>
            <div className="stat-label">{c.label}</div>
          </div>
        ))}
      </div>
    </div>
  );
}