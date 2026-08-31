import { useState, useEffect } from "react";
import { Plus, Trash2, Download, Lock } from "lucide-react";
import Modal from "../../components/ui/Modal";
import FormField from "../../components/ui/FormField";
import piloService from "../../services/piloService";
import academicService from "../../services/academicService";
import teachingService from "../../services/teachingService";
import { getFileUrl } from "../../services/api";
import { useAcademic } from "../../context/AcademicContext";

const EMPTY_FORM = { courseId: "", piloResults: "", achievementPercentage: "" };

export default function PiloAssessment() {
  const { current } = useAcademic();
  const [records, setRecords] = useState([]);
  const [modalOpen, setModalOpen] = useState(false);
  const [form, setForm] = useState(EMPTY_FORM);
  const [file, setFile] = useState(null);
  const [addCourses, setAddCourses] = useState([]);

  const [academicYears, setAcademicYears] = useState([]);
  const [filterYearId, setFilterYearId] = useState("");
  const [filterSemesters, setFilterSemesters] = useState([]);
  const [filterSemesterId, setFilterSemesterId] = useState("");

  useEffect(() => { load(); }, []);

  useEffect(() => {
    academicService.getYears().then((res) => setAcademicYears(res.data)).catch(() => setAcademicYears([]));
  }, []);

  useEffect(() => {
    if (current && !filterYearId) {
      setFilterYearId(String(current.academicYearId));
      academicService.getSemesters(current.academicYearId).then((res) => {
        setFilterSemesters(res.data);
        setFilterSemesterId(String(current.semesterId));
      }).catch(() => {});
    }
  }, [current]);

  const load = () => piloService.getAll().then((res) => setRecords(res.data)).catch(() => setRecords([]));

  const handleFilterYearChange = (e) => {
    const yearId = e.target.value;
    setFilterYearId(yearId);
    setFilterSemesterId("");
    if (yearId) {
      academicService.getSemesters(yearId).then((res) => setFilterSemesters(res.data)).catch(() => setFilterSemesters([]));
    } else {
      setFilterSemesters([]);
    }
  };

  const filteredRecords = records.filter((r) => {
    if (filterYearId && String(r.academicYearId) !== String(filterYearId)) return false;
    if (filterSemesterId && String(r.semesterId) !== String(filterSemesterId)) return false;
    return true;
  });

  const isCurrentSemesterRecord = (r) =>
    current && r.academicYearId === current.academicYearId && r.semesterId === current.semesterId;

  const handleChange = (field) => (e) => setForm((f) => ({ ...f, [field]: e.target.value }));

  const openNew = () => {
    setForm(EMPTY_FORM);
    setFile(null);
    if (current) {
      teachingService.getMyCourses(current.semesterId,true).then((res) => setAddCourses(res.data)).catch(() => setAddCourses([]));
    }
    setModalOpen(true);
  };

  const handleSubmit = async (e) => {
    e.preventDefault();

    if (!file) {
      alert("Please attach the assessment sheet before submitting");
      return;
    }

    const formData = new FormData();
    formData.append("courseId", form.courseId);
    formData.append("piloResults", form.piloResults);
    formData.append("achievementPercentage", form.achievementPercentage);
    formData.append("sheet", file);

    try {
      await piloService.create(formData);
      setModalOpen(false);
      load();
    } catch (err) {
      alert(err.response?.data?.message || "An error occurred");
    }
  };

  const handleDelete = async (id) => {
    if (!confirm("Are you sure you want to delete this record?")) return;
    try {
      await piloService.remove(id);
      load();
    } catch (err) {
      alert(err.response?.data?.message || "An error occurred");
    }
  };

  return (
    <div className="card">
      <div className="card-header">
        <h2>PILO / CILO Assessment</h2>
        <button className="btn-primary" onClick={openNew}>
          <Plus size={16} style={{ verticalAlign: "middle" }} /> Add Record
        </button>
      </div>

      <div className="toolbar" style={{ justifyContent: "flex-start" }}>
        <select value={filterYearId} onChange={handleFilterYearChange}>
          <option value="">All Years</option>
          {academicYears.map((y) => <option key={y.id} value={y.id}>{y.yearName}</option>)}
        </select>
        <select value={filterSemesterId} onChange={(e) => setFilterSemesterId(e.target.value)} disabled={!filterYearId}>
          <option value="">All Semesters</option>
          {filterSemesters.map((s) => <option key={s.id} value={s.id}>{s.semesterName}</option>)}
        </select>
      </div>

      {filteredRecords.length === 0 ? (
        <div className="empty-state">No assessment records found for this selection.</div>
      ) : (
        <div className="data-table-wrapper">
        <table className="data-table">
          <thead>
            <tr><th>Year</th><th>Semester</th><th>Course</th><th>PILO Result</th><th>Achievement %</th><th>Sheet</th><th></th></tr>
          </thead>
          <tbody>
            {filteredRecords.map((r) => {
              const editable = isCurrentSemesterRecord(r);
              return (
                <tr key={r.id}>
                  <td>{r.academicYear}</td>
                  <td>{r.semester}</td>
                  <td>{r.course}</td>
                  <td>{r.piloResults || "—"}</td>
                  <td>{r.achievementPercentage}%</td>
                  <td>
                    {r.sheetUrl ? (
                      <a className="icon-btn" href={getFileUrl(r.sheetUrl)} target="_blank" rel="noreferrer" title="Download sheet">
                        <Download size={16} />
                      </a>
                    ) : (
                      <span style={{ color: "var(--color-ink-soft)", fontSize: 13 }}>—</span>
                    )}
                  </td>
                  <td>
                    <div className="row-actions">
                      {editable ? (
                        <button className="icon-btn danger" onClick={() => handleDelete(r.id)}><Trash2 size={16} /></button>
                      ) : (
                        <Lock size={14} color="var(--color-ink-soft)" title="Only editable during the current semester" />
                      )}
                    </div>
                  </td>
                </tr>
              );
            })}
          </tbody>
        </table>
        </div>
      )}

      {modalOpen && (
        <Modal title="Add PILO/CILO Record" onClose={() => setModalOpen(false)}>
          {current && (
            <p className="form-hint" style={{ marginBottom: 16 }}>
              This record will be added to: <strong>{current.academicYearName} — {current.semesterName}</strong>
            </p>
          )}
          <form onSubmit={handleSubmit}>
            <FormField label="Course" hint="Only courses you teach this semester are listed">
              <select value={form.courseId} onChange={handleChange("courseId")} required>
                <option value="">Select course</option>
                {addCourses.map((c) => <option key={c.id} value={c.id}>{c.courseCode} — {c.courseName}</option>)}
              </select>
            </FormField>

            <FormField label="PILO Results">
              <textarea rows={3} value={form.piloResults} onChange={handleChange("piloResults")} />
            </FormField>

            <FormField label="Achievement Percentage">
              <input type="number" min="0" max="100" value={form.achievementPercentage} onChange={handleChange("achievementPercentage")} />
            </FormField>

            <FormField label="Assessment Sheet (required)">
              <input type="file" accept=".xlsx,.xls,.pdf" onChange={(e) => setFile(e.target.files[0])} required/>
            </FormField>

            <div className="modal-footer">
              <button type="button" className="btn-secondary" onClick={() => setModalOpen(false)}>Cancel</button>
              <button type="submit" className="btn-primary">Save</button>
            </div>
          </form>
        </Modal>
      )}
    </div>
  );
}