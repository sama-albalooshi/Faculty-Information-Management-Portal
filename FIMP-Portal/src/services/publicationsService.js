import api from "./api";

const publicationsService = {
  getAll: () => api.get("/publications/me"),
  create: (formData) =>
    api.post("/publications", formData, { headers: { "Content-Type": "multipart/form-data" } }),
  update: (id, formData) =>
    api.put(`/publications/${id}`, formData, { headers: { "Content-Type": "multipart/form-data" } }),
  remove: (id) => api.delete(`/publications/${id}`),
};

export default publicationsService;