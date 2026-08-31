import { useState } from "react";
import { FileDown } from "lucide-react";
import FormField from "../../components/ui/FormField";
import adminService from "../../services/adminService";
import { DEPARTMENTS } from "../../constants/departments";

const REPORT_TYPES = [
  { value: "faculty-summary", label: "Faculty Summary Report" },
  { value: "publications", label: "Publications Report" },
  { value: "teaching-load", label: "Teaching Load Report" },
];

export default function Reports() {
  const [reportType, setReportType] = useState(REPORT_TYPES[0].value);
  const [format, setFormat] = useState("pdf");
  const [department, setDepartment] = useState("all");
  const [generating, setGenerating] = useState(false);

  const handleGenerate = async () => {
    setGenerating(true);
    try {
      const res = await adminService.generateReport({ type: reportType, format, department });
      const url = window.URL.createObjectURL(new Blob([res.data]));
      const link = document.createElement("a");
      link.href = url;
      link.setAttribute("download", `${reportType}.${format === "excel" ? "xlsx" : "pdf"}`);
      document.body.appendChild(link);
      link.click();
      link.remove();
    } catch (err) {
      alert("Failed to generate report . Please try again.");
    } finally {
      setGenerating(false);
    }
  };

  return (
    <div className="card">
      <div className="card-header">
        <h2>Generate Reports</h2>
      </div>

      <div className="form-grid">
        <FormField label="Report Type">
          <select value={reportType} onChange={(e) => setReportType(e.target.value)}>
            {REPORT_TYPES.map((r) => <option key={r.value} value={r.value}>{r.label}</option>)}
          </select>
        </FormField>
        <FormField label="Format">
          <select value={format} onChange={(e) => setFormat(e.target.value)}>
            <option value="pdf">PDF</option>
            <option value="excel">Excel</option>
          </select>
        </FormField>
        <FormField label="Department">
            <select value={department} onChange={(e) => setDepartment(e.target.value)}>
                <option value="all">All Departments</option>
                {DEPARTMENTS.map((d) => <option key={d} value={d}>{d}</option>)}
            </select>
        </FormField>
      </div>

      <button className="btn-primary" onClick={handleGenerate} disabled={generating}>
        <FileDown size={16} style={{ verticalAlign: "middle", marginRight: 6 }} />
        {generating ? "Generating..." : "Generate & Download"}
      </button>
    </div>
  );
}