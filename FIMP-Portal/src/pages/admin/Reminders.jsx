import { useState, useEffect } from "react";
import { Bell, Check, X } from "lucide-react";
import adminService from "../../services/adminService";
import { REMINDER_TYPES } from "../../constants/reminderTypes";

export default function Reminders() {
  const [type, setType] = useState(REMINDER_TYPES[0].value);
  const [candidates, setCandidates] = useState([]);
  const [sending, setSending] = useState(false);

  useEffect(() => { loadCandidates(); }, [type]);

  const loadCandidates = () => {
    adminService.getReminderCandidates(type).then((res) => setCandidates(res.data)).catch(() => setCandidates([]));
  };

  const handleSendAll = async () => {
    setSending(true);
    try {
      await adminService.sendBulkReminders(type);
      loadCandidates();
    } finally {
      setSending(false);
    }
  };

  return (
    <div className="card">
      <div className="card-header">
        <h2>Reminders</h2>
        <button className="btn-primary" onClick={handleSendAll} disabled={candidates.length === 0 || sending}>
          <Bell size={16} style={{ verticalAlign: "middle", marginRight: 6 }} />
          {sending ? "Sending..." : "Send to All"}
        </button>
      </div>

      <div className="toolbar" style={{ justifyContent: "flex-start" }}>
        <select value={type} onChange={(e) => setType(e.target.value)}>
          {REMINDER_TYPES.map((t) => <option key={t.value} value={t.value}>{t.label}</option>)}
        </select>
      </div>

      {candidates.length === 0 ? (
        <div className="empty-state">No faculty members need this reminder right now 🎉</div>
      ) : (
        <div className="data-table-wrapper">
        <table className="data-table">
          <thead><tr><th>Name</th><th>Department</th><th>Status</th><th>Sent At</th><th>Sent</th></tr></thead>
          <tbody>
            {candidates.map((c) => (
              <tr key={c.id}>
                <td>{c.fullName}</td>
                <td>{c.department}</td>
                <td style={{ color: "var(--color-ink-soft)", fontSize: 13 }}>{c.detail}</td>
                <td style={{ color: "var(--color-ink-soft)", fontSize: 13 }}>
                  {c.sentAt ? new Date(c.sentAt).toLocaleString() : "—"}
                </td>
                <td>
                  {c.sentAt ? (
                    <Check size={16} color="var(--color-success)" />
                  ) : (
                    <X size={16} color="var(--color-ink-soft)" />
                  )}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>)}
    </div>
  );
}