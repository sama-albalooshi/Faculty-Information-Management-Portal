import api from "./api";

const notificationsService = {
  getMine: () => api.get("/notifications/me"),
  markAsRead: (id) => api.post(`/notifications/${id}/read`),
  markAllAsRead: () => api.post("/notifications/mark-all-read"),
};

export default notificationsService;