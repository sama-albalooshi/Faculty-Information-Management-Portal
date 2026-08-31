import { useState, useEffect } from "react";
import { Search, Eye, CheckCircle2 } from "lucide-react";
import StatusBadge from "../../components/ui/StatusBadge";
import Modal from "../../components/ui/Modal";
import adminService from "../../services/adminService";
import { DEPARTMENTS } from "../../constants/departments";

export default function FacultyRecords() {
  const [records, setRecords] = useState([]);
  const [search, setSearch] = useState("");
  const [statusFilter, setStatusFilter] = useState("");
  const [selected, setSelected] = useState(null);
  const [deptFilter, setDeptFilter] = useState("");

  useEffect(() => { load(); }, [search, statusFilter, deptFilter]);

  const load = () => {
    adminService
      .getAllFaculty({ search, status: statusFilter, department: deptFilter })
      .then((res) => setRecords(res.data))
      .catch(() => setRecords([]));
  };

  const handleApprove = async (id) => {
    await adminService.approveSubmission(id);
    load();
  };

  return (
    <div className="card">
      <div className="card-header">
        <h2>Faculty Records</h2>
      </div>

      <div className="toolbar">
        <div style={{ position: "relative", flex: 1 }}>
          <Search size={16} style={{ position: "absolute", left: 12, top: 12, color: "var(--color-ink-soft)" }} />
          <input
            type="text"
            placeholder="Search by name..."
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            style={{ paddingLeft: 36 }}
          />
        </div>
        <select value={statusFilter} onChange={(e) => setStatusFilter(e.target.value)}>
          <option value="">All Statuses</option>
          <option>Submitted</option>
          <option>Draft</option>
          <option>Approved</option>
        </select>
        <select value={deptFilter} onChange={(e) => setDeptFilter(e.target.value)}>
            <option value="">All Departments</option>
            {DEPARTMENTS.map((d) => <option key={d} value={d}>{d}</option>)}
        </select>
      </div>

      {records.length === 0 ? (
        <div className="empty-state">No matching results.</div>
      ) : (
        <div className="data-table-wrapper">
        <table className="data-table">
          <thead>
            <tr><th>Name</th><th>Department</th><th>Completion</th><th>Status</th><th></th></tr>
          </thead>
          <tbody>
            {records.map((r) => (
              <tr key={r.id}>
                <td>{r.fullName}</td>
                <td>{r.department}</td>
                <td>{r.completionPercentage}%</td>
                <td><StatusBadge status={r.status} /></td>
                <td>
                  <div className="row-actions">
                    <button className="icon-btn" onClick={() => setSelected(r)}><Eye size={16} /></button>
                    {r.status === "Submitted" && !r.approved && (
                      <button className="icon-btn" onClick={() => handleApprove(r.id)}><CheckCircle2 size={16} /></button>
                    )}
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>)}

      {selected && (
        <Modal title={selected.fullName} onClose={() => setSelected(null)}>
          <p><strong>Department:</strong> {selected.department}</p>
          <p><strong>Email:</strong> {selected.email}</p>
          <p><strong>Position:</strong> {selected.position}</p>
          <p><strong>Completion:</strong> {selected.completionPercentage}%</p>
          <p><strong>Status:</strong> <StatusBadge status={selected.status} /></p>
        </Modal>
      )}
    </div>
  );
}