import api from "./api";

const semesterSubmissionService = {
  getCurrent: () => api.get("/semestersubmission/current"),
  submit: () => api.post("/semestersubmission/submit"),
};
export default semesterSubmissionService;