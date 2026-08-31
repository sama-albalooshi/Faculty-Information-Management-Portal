import api from "./api";

const academicService = {
  getYears: () => api.get("/academic/years"),
  getSemesters: (academicYearId) => api.get("/academic/semesters", { params: { academicYearId } }),
  getCurrent: () => api.get("/academic/current"),
};

export default academicService;