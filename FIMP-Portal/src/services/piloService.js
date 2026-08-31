import api from "./api";

const piloService = {
  getAll: () => api.get("/piloassessment/me"),
  create: (formData) =>
    api.post("/piloassessment", formData, { headers: { "Content-Type": "multipart/form-data" } }),
  remove: (id) => api.delete(`/piloassessment/${id}`),
};

export default piloService;