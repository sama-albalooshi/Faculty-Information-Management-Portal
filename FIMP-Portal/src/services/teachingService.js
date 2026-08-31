import api from "./api";

const teachingService = {
  getAll: () => api.get("/teachinginfo/me"),
  getMyCourses: (semesterId, excludeAssessed = false) =>
    api.get("/teachinginfo/my-courses", { params: { semesterId, excludeAssessed } }),
  create: (data) => api.post("/teachinginfo", data),
  update: (id, data) => api.put(`/teachinginfo/${id}`, data),
  remove: (id) => api.delete(`/teachinginfo/${id}`),
};
export default teachingService;