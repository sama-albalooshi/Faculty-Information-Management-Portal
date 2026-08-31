import { useState, useEffect } from "react";
import { Upload, Trash2, Eye, FileText } from "lucide-react";
import documentsService from "../../services/documentsService";
import { getFileUrl } from "../../services/api";
import { DOCUMENT_TYPES } from "../../constants/documentTypes";

export default function Documents() {
  const [allDocs, setAllDocs] = useState([]);
  const [activeType, setActiveType] = useState(DOCUMENT_TYPES[0]);
  const [uploading, setUploading] = useState(false);

  useEffect(() => { load(); }, []);
  const load = () => documentsService.getAll().then((res) => setAllDocs(res.data)).catch(() => setAllDocs([]));

  const docsForActiveType = allDocs.filter((d) => d.documentType === activeType);
  const isCvType = activeType === "CV";
  const cvAlreadyUploaded = isCvType && docsForActiveType.length > 0;

  const handleUpload = async (e) => {
    const file = e.target.files[0];
    if (!file) return;

    setUploading(true);
    try {
      const formData = new FormData();
      formData.append("file", file);
      formData.append("documentType", activeType);
      await documentsService.upload(formData);
      e.target.value = "";
      load();
    } catch (err) {
      alert(err.response?.data?.message || "Failed to upload file");
    } finally {
      setUploading(false);
    }
  };

  const handleDelete = async (id) => {
    if (!confirm("Are you sure you want to delete this document?")) return;
    await documentsService.remove(id);
    load();
  };

  const handlePreview = (doc) => {
    window.open(getFileUrl(doc.filePath), "_blank");
  };

  return (
    <div className="card">
      <div className="card-header">
        <h2>Documents</h2>
      </div>

      {/* Tabs */}
      <div className="doc-tabs">
        {DOCUMENT_TYPES.map((type) => {
          const count = allDocs.filter((d) => d.documentType === type).length;
          return (
            <button
              key={type}
              className={`doc-tab ${activeType === type ? "active" : ""}`}
              onClick={() => setActiveType(type)}
            >
              {type}
              <span className="doc-tab-count">{count}</span>
            </button>
          );
        })}
      </div>

      {/* Upload button */}
      {!cvAlreadyUploaded && (
        <div className="toolbar" style={{ justifyContent: "flex-end" }}>
          <label className="btn-primary" style={{ display: "inline-flex", alignItems: "center", gap: 6, cursor: "pointer" }}>
            <Upload size={16} />
            {uploading ? "Uploading..." : `Upload ${activeType}`}
            <input type="file" hidden onChange={handleUpload} disabled={uploading} />
          </label>
        </div>
      )}

      {isCvType && cvAlreadyUploaded && (
        <p className="form-hint" style={{ marginBottom: 16 }}>
          There is an existing CV uploaded. Please delete it first if you want to upload a new one.
        </p>
      )}

      {/* Document list */}
      {docsForActiveType.length === 0 ? (
        <div className="empty-state">There are no files uploaded under "{activeType}".</div>
      ) : (
        <div className="data-table-wrapper">
        <table className="data-table">
          <thead>
            <tr><th>File Name</th><th>Uploaded</th><th></th></tr>
          </thead>
          <tbody>
            {docsForActiveType.map((d) => (
              <tr key={d.id}>
                <td>
                  <FileText size={14} style={{ verticalAlign: "middle", marginRight: 6, color: "var(--color-ink-soft)" }} />
                  {d.fileName}
                </td>
                <td>{new Date(d.uploadedAt).toLocaleDateString()}</td>
                <td>
                  <div className="row-actions">
                    <button className="icon-btn" onClick={() => handlePreview(d)} title="Preview">
                      <Eye size={16} />
                    </button>
                    <button className="icon-btn danger" onClick={() => handleDelete(d.id)} title="Delete">
                      <Trash2 size={16} />
                    </button>
                  </div>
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