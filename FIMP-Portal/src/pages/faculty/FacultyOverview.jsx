import { useState, useEffect } from "react";
import { BookOpen, FileText, UserCircle, CheckCircle2 } from "lucide-react";
import { useAuth } from "../../context/AuthContext";
import { useAcademic } from "../../context/AcademicContext";
import StatusBadge from "../../components/ui/StatusBadge";
import teachingService from "../../services/teachingService";
import publicationsService from "../../services/publicationsService";
import facultyProfileService from "../../services/facultyProfileService";
import semesterSubmissionService from "../../services/semesterSubmissionService";

export default function FacultyOverview() {
  const { user } = useAuth();
  const { current } = useAcademic();
  const [stats, setStats] = useState({ courses: 0, publications: 0, profileCompletion: 0 });
  const [submission, setSubmission] = useState(null);
  const [submitting, setSubmitting] = useState(false);

  useEffect(() => {
    facultyProfileService.getCompletion().then((res) => setStats((s) => ({ ...s, profileCompletion: res.data.percentage }))).catch(() => {});
    loadSubmission();
  }, []);

  useEffect(() => {
    if (!current) return;

    teachingService.getAll().then((res) => {
      const count = res.data.filter(
        (t) => t.academicYearId === current.academicYearId && t.semesterId === current.semesterId
      ).length;
      setStats((s) => ({ ...s, courses: count }));
    }).catch(() => {});

    const currentYearText = current.academicYearName?.split("/")[0] || "";
    publicationsService.getAll().then((res) => {
      const count = res.data.filter((p) => p.publicationYear === currentYearText).length;
      setStats((s) => ({ ...s, publications: count }));
    }).catch(() => {});
  }, [current]);

  const loadSubmission = () => {
    semesterSubmissionService.getCurrent().then((res) => setSubmission(res.data)).catch(() =>
      setSubmission({ semester: "", completionPercentage: 0, status: "Draft" })
    );
  };

  const handleSubmit = async () => {
    setSubmitting(true);
    try {
      await semesterSubmissionService.submit();
      loadSubmission();
    } catch (e) {
      alert(e.response?.data?.message || "Submission failed");
    }
    setSubmitting(false);
  };

  return (
    <div>
      <h2 style={{ marginBottom: 4 }}>Welcome back, {user?.fullName?.split(" ")[0] || "Faculty"}</h2>
      <p style={{ color: "var(--color-ink-soft)", marginBottom: 24, fontSize: 14 }}>
        Here's a quick summary of your information on the platform
      </p>

      <div className="stat-grid">
        <div className="stat-card">
          <BookOpen size={20} color="var(--color-primary)" style={{ marginBottom: 8 }} />
          <div className="stat-value">{stats.courses}</div>
          <div className="stat-label">Courses This Semester</div>
        </div>
        <div className="stat-card">
          <FileText size={20} color="var(--color-primary)" style={{ marginBottom: 8 }} />
          <div className="stat-value">{stats.publications}</div>
          <div className="stat-label">Publications this Year</div>
        </div>
        <div className="stat-card">
          <UserCircle size={20} color="var(--color-primary)" style={{ marginBottom: 8 }} />
          <div className="stat-value">{stats.profileCompletion}%</div>
          <div className="stat-label">Profile Completion</div>
        </div>
      </div>

      {submission && (
        <div className="card">
          <div className="card-header">
            <h2 style={{ fontSize: 16 }}>Semester Submission Status</h2>
            <StatusBadge status={submission.status} />
          </div>
          <p style={{ color: "var(--color-ink-soft)", fontSize: 14, marginBottom: 12 }}>{submission.semester}</p>
          <div style={{ height: 8, background: "var(--color-bg)", borderRadius: 8, overflow: "hidden", marginBottom: 8 }}>
            <div style={{
              width: `${submission.completionPercentage}%`, height: "100%",
              background: submission.completionPercentage === 100 ? "var(--color-success)" : "var(--color-accent)",
            }} />
          </div>
          <p className="form-hint" style={{ marginBottom: 16 }}>
            {submission.completionPercentage}% complete — based on teaching info and PILO/CILO assessment
          </p>

          {submission.status === "Submitted" || submission.status === "Approved" ? (
            <p style={{ color: "var(--color-success)", display: "flex", alignItems: "center", gap: 6, fontSize: 14 }}>
              <CheckCircle2 size={18} />
              Submitted on {submission.submissionDate ? new Date(submission.submissionDate).toLocaleDateString() : ""}
            </p>
          ) : (
            <>
              <button
                className="btn-primary"
                onClick={handleSubmit}
                disabled={submitting || submission.completionPercentage < 100}
              >
                {submitting ? "Submitting..." : "Submit for this Semester"}
              </button>
              {submission.completionPercentage < 100 && (
                <p className="form-hint" style={{ marginTop: 10 }}>
                  Complete your teaching info and PILO/CILO assessment for all your courses before submitting.
                </p>
              )}
            </>
          )}
        </div>
      )}
    </div>
  );
}