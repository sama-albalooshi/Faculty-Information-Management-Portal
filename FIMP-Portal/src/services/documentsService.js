import api from "./api";

const documentsService = {
  getAll: () => api.get("/documents/me"),
  upload: (formData) =>
    api.post("/documents", formData, { headers: { "Content-Type": "multipart/form-data" } }),
  remove: (id) => api.delete(`/documents/${id}`),
};
export default documentsService;