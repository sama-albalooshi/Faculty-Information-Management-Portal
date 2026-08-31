import { useState, useEffect } from "react";
import { Plus, Pencil, Trash2, Download } from "lucide-react";
import Modal from "../../components/ui/Modal";
import FormField from "../../components/ui/FormField";
import StatusBadge from "../../components/ui/StatusBadge";
import publicationsService from "../../services/publicationsService";
import { getFileUrl } from "../../services/api";

const EMPTY = { title: "", authors: "", publisher: "", publicationYear: "", doi: "", status: "Under Review" };

export default function Publications() {
  const [records, setRecords] = useState([]);
  const [modalOpen, setModalOpen] = useState(false);
  const [form, setForm] = useState(EMPTY);
  const [file, setFile] = useState(null);
  const [editingId, setEditingId] = useState(null);

  useEffect(() => { load(); }, []);
  const load = () => publicationsService.getAll().then((res) => setRecords(res.data)).catch(() => setRecords([]));

  const openNew = () => { setForm(EMPTY); setFile(null); setEditingId(null); setModalOpen(true); };
  const openEdit = (r) => {
    setForm({
      title: r.title, authors: r.authors, publisher: r.publisher,
      publicationYear: r.publicationYear, doi: r.doi, status: r.status,
    });
    setFile(null);
    setEditingId(r.id);
    setModalOpen(true);
  };
  const handleChange = (field) => (e) => setForm((f) => ({ ...f, [field]: e.target.value }));

  const handleSubmit = async (e) => {
    e.preventDefault();
    const formData = new FormData();
    formData.append("title", form.title);
    formData.append("authors", form.authors);
    formData.append("publisher", form.publisher);
    formData.append("publicationYear", form.publicationYear);
    formData.append("doi", form.doi);
    formData.append("status", form.status);
    if (file) formData.append("pdf", file);

    if (editingId) await publicationsService.update(editingId, formData);
    else await publicationsService.create(formData);

    setModalOpen(false);
    load();
  };

  const handleDelete = async (id) => {
    if (!confirm("Are you sure you want to delete this publication?")) return;
    await publicationsService.remove(id);
    load();
  };

  return (
    <div className="card">
      <div className="card-header">
        <h2>Research Publications</h2>
        <button className="btn-primary" onClick={openNew}>
          <Plus size={16} style={{ verticalAlign: "middle" }} /> Add Publication
        </button>
      </div>

      {records.length === 0 ? (
        <div className="empty-state">No publications added yet.</div>
      ) : (
        <div className="data-table-wrapper">
        <table className="data-table">
          <thead>
            <tr><th>Title</th><th>Year</th><th>Status</th><th>PDF</th><th></th></tr>
          </thead>
          <tbody>
            {records.map((r) => (
              <tr key={r.id}>
                <td>{r.title}</td>
                <td>{r.publicationYear}</td>
                <td><StatusBadge status={r.status} /></td>
                <td>
                  {r.pdfUrl ? (
                    <a className="icon-btn" href={getFileUrl(r.pdfUrl)} target="_blank" rel="noreferrer" title="Download PDF">
                      <Download size={16} />
                    </a>
                  ) : (
                    <span style={{ color: "var(--color-ink-soft)", fontSize: 13 }}>—</span>
                  )}
                </td>
                <td>
                  <div className="row-actions">
                    <button className="icon-btn" onClick={() => openEdit(r)}><Pencil size={16} /></button>
                    <button className="icon-btn danger" onClick={() => handleDelete(r.id)}><Trash2 size={16} /></button>
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    )}

      {modalOpen && (
        <Modal title={editingId ? "Edit Publication" : "Add Publication"} onClose={() => setModalOpen(false)}>
          <form onSubmit={handleSubmit}>
            <FormField label="Title"><input value={form.title} onChange={handleChange("title")} required /></FormField>
            <FormField label="Authors" hint="Separate names with commas">
              <input value={form.authors} onChange={handleChange("authors")} required />
            </FormField>
            <FormField label="Publisher"><input value={form.publisher} onChange={handleChange("publisher")} /></FormField>
            <FormField label="Publication Year">
              <input type="number" value={form.publicationYear} onChange={handleChange("publicationYear")} />
            </FormField>
            <FormField label="DOI"><input value={form.doi} onChange={handleChange("doi")} placeholder="10.xxxx/xxxxx" /></FormField>
            <FormField label="Status">
              <select value={form.status} onChange={handleChange("status")}>
                <option>Published</option><option>Accepted</option><option>Under Review</option>
              </select>
            </FormField>
            <FormField label="PDF File (optional)">
              <input type="file" accept="application/pdf" onChange={(e) => setFile(e.target.files[0])} />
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