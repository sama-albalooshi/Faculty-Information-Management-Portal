import axios from "axios";

const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL,
  headers: { "Content-Type": "application/json" },
});

api.interceptors.request.use((config) => {
  const token = localStorage.getItem("fimp_token");
  if (token) config.headers.Authorization = `Bearer ${token}`;
  return config;
});

api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      localStorage.removeItem("fimp_token");
      localStorage.removeItem("fimp_user");
      window.location.href = "/login";
    }
    return Promise.reject(error);
  }
);

export const getFileUrl = (path) => {
  if (!path) return "";
  if (path.startsWith("http")) return path;
  const baseHost = import.meta.env.VITE_API_URL.replace("/api", "");
  return `${baseHost}${path}`;
};
export default api;