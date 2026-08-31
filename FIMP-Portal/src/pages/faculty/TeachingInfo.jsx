import { useState, useEffect } from "react";
import { Plus, Pencil, Trash2, Lock } from "lucide-react";
import Modal from "../../components/ui/Modal";
import FormField from "../../components/ui/FormField";
import teachingService from "../../services/teachingService";
import academicService from "../../services/academicService";
import { useAcademic } from "../../context/AcademicContext";

const EMPTY_FORM = { courseCode: "", courseName: "", sections: "", students: "", labSupervision: "" };

export default function TeachingInfo() {
  const { current } = useAcademic();
  const [records, setRecords] = useState([]);
  const [modalOpen, setModalOpen] = useState(false);
  const [form, setForm] = useState(EMPTY_FORM);
  const [editingId, setEditingId] = useState(null);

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

  const load = () => teachingService.getAll().then((res) => setRecords(res.data)).catch(() => setRecords([]));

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

  const openNew = () => { setForm(EMPTY_FORM); setEditingId(null); setModalOpen(true); };
  const openEdit = (r) => {
    setForm({
      courseCode: r.courseCode, courseName: r.courseName,
      sections: r.sections, students: r.students, labSupervision: r.labSupervision,
    });
    setEditingId(r.id);
    setModalOpen(true);
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    const payload = {
      courseCode: form.courseCode,
      courseName: form.courseName,
      sections: Number(form.sections),
      students: Number(form.students),
      labSupervision: form.labSupervision,
    };

    try {
      if (editingId) await teachingService.update(editingId, payload);
      else await teachingService.create(payload);
      setModalOpen(false);
      load();
    } catch (err) {
      alert(err.response?.data?.message || "An error occurred");
    }
  };

  const handleDelete = async (id) => {
    if (!confirm("Are you sure you want to delete this record?")) return;
    try {
      await teachingService.remove(id);
      load();
    } catch (err) {
      alert(err.response?.data?.message || "An error occurred");
    }
  };

  return (
    <div className="card">
      <div className="card-header">
        <h2>Teaching Information</h2>
        <button className="btn-primary" onClick={openNew}>
          <Plus size={16} style={{ verticalAlign: "middle" }} /> Add Course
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
        <div className="empty-state">No courses found for this selection.</div>
      ) : (
        <div className="data-table-wrapper">
        <table className="data-table">
          <thead>
            <tr>
              <th>Year</th><th>Semester</th><th>Course Code</th><th>Course</th>
              <th>Sections</th><th>Students</th><th></th>
            </tr>
          </thead>
          <tbody>
            {filteredRecords.map((r) => {
              const editable = isCurrentSemesterRecord(r);
              return (
                <tr key={r.id}>
                  <td>{r.academicYear}</td>
                  <td>{r.semester}</td>
                  <td>{r.courseCode}</td>
                  <td>{r.courseName}</td>
                  <td>{r.sections}</td>
                  <td>{r.students}</td>
                  <td>
                    <div className="row-actions">
                      {editable ? (
                        <>
                          <button className="icon-btn" onClick={() => openEdit(r)}><Pencil size={16} /></button>
                          <button className="icon-btn danger" onClick={() => handleDelete(r.id)}><Trash2 size={16} /></button>
                        </>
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
        <Modal title={editingId ? "Edit Course" : "Add Course"} onClose={() => setModalOpen(false)}>
          {!editingId && current && (
            <p className="form-hint" style={{ marginBottom: 16 }}>
              This course will be added to: <strong>{current.academicYearName} — {current.semesterName}</strong>
            </p>
          )}
          <form onSubmit={handleSubmit}>
            <FormField label="Course Code">
              <input value={form.courseCode} onChange={handleChange("courseCode")} placeholder="ITCS 214" required />
            </FormField>
            <FormField label="Course Name">
              <input value={form.courseName} onChange={handleChange("courseName")} required />
            </FormField>
            <FormField label="Number of Sections">
              <input type="number" value={form.sections} onChange={handleChange("sections")} />
            </FormField>
            <FormField label="Number of Students">
              <input type="number" value={form.students} onChange={handleChange("students")} />
            </FormField>
            <FormField label="Laboratory Supervision">
              <input value={form.labSupervision} onChange={handleChange("labSupervision")} placeholder="If applicable" />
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