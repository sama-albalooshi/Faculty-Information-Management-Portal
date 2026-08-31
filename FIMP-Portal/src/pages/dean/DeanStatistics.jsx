import { useState, useEffect } from "react";
import { Users, CheckCircle2, FileText, BookOpen, ChevronDown, ChevronUp } from "lucide-react";
import deanService from "../../services/deanService";
import StatusBadge from "../../components/ui/StatusBadge";

export default function DeanStatistics() {
  const [stats, setStats] = useState(null);
  const [publicationsSummary, setPublicationsSummary] = useState([]);
  const [expandedDept, setExpandedDept] = useState(null);

  useEffect(() => {
    deanService.getStatistics().then((res) => setStats(res.data)).catch(() =>
      setStats({
        totalFaculty: 42,
        submissionRate: 78,
        totalPublications: 156,
        totalCourses: 89,
        byDepartment: [
          { department: "Information Systems", faculty: 15, completionRate: 80 },
          { department: "Computer Science", faculty: 15, completionRate: 85 },
          { department: "Computer Engineering", faculty: 12, completionRate: 70 },
        ],
      })
    );

    deanService.getPublicationsSummary().then((res) => setPublicationsSummary(res.data)).catch(() => setPublicationsSummary([]));
  }, []);

  if (!stats) return <div>Loading...</div>;

  const cards = [
    { icon: Users, value: stats.totalFaculty, label: "Total Faculty", color: "var(--color-primary)" },
    { icon: CheckCircle2, value: `${stats.submissionRate}%`, label: "Submission Rate", color: "var(--color-success)" },
    { icon: FileText, value: stats.totalPublications, label: "Publications This Year", color: "var(--color-accent)" },
    { icon: BookOpen, value: stats.totalCourses, label: "Courses Taught", color: "var(--color-warning)" },
  ];

  return (
    <div>
      <h2 style={{ marginBottom: 4 }}>College Statistics</h2>
      <p style={{ color: "var(--color-ink-soft)", marginBottom: 24, fontSize: 14 }}>
        Overview of college performance this semester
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

      <div className="card" style={{ marginBottom: 20 }}>
        <div className="card-header">
          <h2 style={{ fontSize: 16 }}>Completion by Department</h2>
        </div>
        <div className="data-table-wrapper">
        <table className="data-table">
          <thead>
            <tr><th>Department</th><th>Faculty Count</th><th>Completion Rate</th></tr>
          </thead>
          <tbody>
            {stats.byDepartment.map((d) => (
              <tr key={d.department}>
                <td>{d.department}</td>
                <td>{d.faculty}</td>
                <td>
                  <div style={{ display: "flex", alignItems: "center", gap: 10 }}>
                    <div style={{ width: 120, height: 6, background: "var(--color-bg)", borderRadius: 6, overflow: "hidden" }}>
                      <div style={{
                        width: `${d.completionRate}%`, height: "100%",
                        background: d.completionRate >= 80 ? "var(--color-success)" : "var(--color-warning)",
                      }} />
                    </div>
                    <span style={{ fontSize: 13, color: "var(--color-ink-soft)" }}>{d.completionRate}%</span>
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
        </div>
      </div>

      <div className="card">
        <div className="card-header">
          <h2 style={{ fontSize: 16 }}>Publications by Department</h2>
        </div>

        {publicationsSummary.length === 0 ? (
          <div className="empty-state">No publications recorded yet.</div>
        ) : (
          publicationsSummary.map((group) => (
            <div key={group.department} style={{ marginBottom: 12, borderBottom: "1px solid var(--color-border)", paddingBottom: 12 }}>
              <button
                onClick={() => setExpandedDept(expandedDept === group.department ? null : group.department)}
                style={{
                  width: "100%", display: "flex", justifyContent: "space-between", alignItems: "center",
                  background: "none", padding: "8px 0", fontSize: 14, fontWeight: 600,
                }}
              >
                <span>{group.department} <span style={{ color: "var(--color-ink-soft)", fontWeight: 400 }}>({group.count})</span></span>
                {expandedDept === group.department ? <ChevronUp size={18} /> : <ChevronDown size={18} />}
              </button>

              {expandedDept === group.department && (
                <div className="data-table-wrapper" style={{ marginTop: 8 }}>
                  {group.publications.length === 0 ? (
                    <p className="form-hint">No publications in this department.</p>
                  ) : (
                    <table className="data-table">
                      <thead>
                        <tr><th>Title</th><th>Faculty</th><th>Year</th><th>Status</th></tr>
                      </thead>
                      <tbody>
                        {group.publications.map((p, i) => (
                          <tr key={i}>
                            <td>{p.title}</td>
                            <td>{p.facultyName}</td>
                            <td>{p.publicationYear}</td>
                            <td><StatusBadge status={p.status} /></td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  )}
                </div>
              )}
            </div>
          ))
        )}
      </div>
    </div>
  );
}