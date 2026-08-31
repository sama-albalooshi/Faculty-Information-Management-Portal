import api from "./api";

const adminService = {
  getAllFaculty: (params) => api.get("/admin/faculty", { params }),
  getFacultyDetail: (id) => api.get(`/admin/faculty/${id}`),
  approveSubmission: (id) => api.post(`/admin/faculty/${id}/approve`),
  getStats: () => api.get("/admin/dashboard/stats"),
  generateReport: (params) => api.get("/admin/reports/generate", { params, responseType: "blob" }),
  getReminderCandidates: (type) => api.get("/admin/reminders/candidates", { params: { type } }),
  sendBulkReminders: (type) => api.post("/admin/reminders/bulk", { type }),
};

export default adminService;