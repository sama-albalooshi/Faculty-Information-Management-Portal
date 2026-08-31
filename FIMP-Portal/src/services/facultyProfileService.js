import api from "./api";

const facultyProfileService = {
  getMyProfile: () => api.get("/facultyprofile/me"),
  updateMyProfile: (data) => api.put("/facultyprofile/me", data),
  uploadPhoto: (formData) =>
    api.post("/facultyprofile/me/photo", formData, {
      headers: { "Content-Type": "multipart/form-data" },
    }),
    getCompletion: () => api.get("/facultyprofile/me/completion"),
};

export default facultyProfileService;