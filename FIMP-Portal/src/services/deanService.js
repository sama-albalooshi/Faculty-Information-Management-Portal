import api from "./api";

const deanService = {
  getStatistics: () => api.get("/dean/statistics"),
  getDepartmentSummaries: () => api.get("/dean/summaries"),
  downloadSummary: (department) =>
    api.get(`/dean/summaries/${department}/download`, { responseType: "blob" }),
  getPublicationsSummary: () => api.get("/dean/publications-summary"),
};

export default deanService;