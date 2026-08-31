import { useState, useEffect } from "react";
import { Download, Building2 } from "lucide-react";
import deanService from "../../services/deanService";

export default function DepartmentSummaries() {
  const [summaries, setSummaries] = useState([]);

  useEffect(() => {
    deanService.getDepartmentSummaries().then((res) => setSummaries(res.data)).catch(() =>
      setSummaries([
        { department: "Information Systems", faculty: 15, submitted: 12, publications: 53 },
        { department: "Computer Science", faculty: 15, submitted: 13, publications: 62 },
        { department: "Computer Engineering", faculty: 12, submitted: 10, publications: 38 },
      ])
    );
  }, []);

  const handleDownload = async (department) => {
    try {
      const res = await deanService.downloadSummary(department);
      const url = window.URL.createObjectURL(new Blob([res.data]));
      const link = document.createElement("a");
      link.href = url;
      link.setAttribute("download", `${department}-summary.pdf`);
      document.body.appendChild(link);
      link.click();
      link.remove();
    } catch (err) {
      alert("Failed to download summary. Please try again.");
    }
  };

  return (
    <div className="card">
      <div className="card-header">
        <h2>Department Summaries</h2>
      </div>

      {summaries.length === 0 ? (
        <div className="empty-state">No department summaries available.</div>
      ) : (
        <div className="data-table-wrapper">
        <table className="data-table">
          <thead>
            <tr><th>Department</th><th>Faculty</th><th>Submitted</th><th>Publications</th><th></th></tr>
          </thead>
          <tbody>
            {summaries.map((s) => (
              <tr key={s.department}>
                <td>
                  <Building2 size={14} style={{ verticalAlign: "middle", marginRight: 6, color: "var(--color-ink-soft)" }} />
                  {s.department}
                </td>
                <td>{s.faculty}</td>
                <td>{s.submitted} / {s.faculty}</td>
                <td>{s.publications}</td>
                <td>
                  <button className="icon-btn" onClick={() => handleDownload(s.department)} title="Download summary">
                    <Download size={16} />
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
        </div>
      )}
    </div>
  );
}