import { useState, useEffect } from "react";
import { CheckCircle2 } from "lucide-react";
import StatusBadge from "../../components/ui/StatusBadge";
import semesterSubmissionService from "../../services/semesterSubmissionService";

export default function SemesterSubmission() {
  const [data, setData] = useState(null);
  const [submitting, setSubmitting] = useState(false);

  useEffect(() => {
    semesterSubmissionService.getCurrent().then((res) => setData(res.data)).catch(() =>
      setData({ semester: "First 2025/2026", completionPercentage: 40, status: "Draft", submissionDate: null })
    );
  }, []);

  const handleSubmit = async () => {
    setSubmitting(true);
    try {
      await semesterSubmissionService.submit();
    } catch (e) {}
    setSubmitting(false);
  };

  if (!data) return <div>Loading...</div>;

  return (
    <div className="card">
      <div className="card-header">
        <h2>Semester Submission</h2>
        <StatusBadge status={data.status} />
      </div>

      <p style={{ color: "var(--color-ink-soft)", marginBottom: 20 }}>{data.semester}</p>

      <div style={{ marginBottom: 24 }}>
        <div style={{ display: "flex", justifyContent: "space-between", marginBottom: 6, fontSize: 13 }}>
          <span>Completion</span><span>{data.completionPercentage}%</span>
        </div>
        <div style={{ height: 8, background: "var(--color-bg)", borderRadius: 8, overflow: "hidden" }}>
          <div style={{
            width: `${data.completionPercentage}%`, height: "100%",
            background: data.completionPercentage === 100 ? "var(--color-success)" : "var(--color-accent)",
          }} />
        </div>
      </div>

      {data.status === "Submitted" ? (
        <p style={{ color: "var(--color-success)", display: "flex", alignItems: "center", gap: 6 }}>
          <CheckCircle2 size={18} /> Submitted on {new Date(data.submissionDate).toLocaleDateString()}
        </p>
      ) : (
        <button className="btn-primary" onClick={handleSubmit} disabled={submitting || data.completionPercentage < 100}>
          {submitting ? "Submitting..." : "Submit for this Semester"}
        </button>
      )}
      {data.completionPercentage < 100 && data.status !== "Submitted" && (
        <p className="form-hint" style={{ marginTop: 10 }}>You must complete 100% of the information before submitting.</p>
      )}
    </div>
  );
}