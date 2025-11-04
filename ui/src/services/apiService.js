import axios from "axios";

// ✅ Base API configuration
const api = axios.create({
  baseURL: "https://localhost:5000/api", // 🔹 Replace with your actual API base URL
  headers: {
    "Content-Type": "application/json",
  },
});

// ✅ Automatically attach JWT token (if stored in localStorage)
api.interceptors.request.use(
  (config) => {
    const token = localStorage.getItem("token");
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  },
  (error) => Promise.reject(error)
);

// ✅ Handle API errors globally
api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      console.error("Unauthorized! Please login again.");
      // Optionally redirect to login page or clear token
      // localStorage.removeItem("token");
      // window.location.href = "/login";
    }
    return Promise.reject(error);
  }
);

// ✅ Generic CRUD methods for easy use
const apiService = {
  get: (url, params = {}) => api.get(url, { params }),
  post: (url, data) => api.post(url, data),
  put: (url, data) => api.put(url, data),
  patch: (url, data) => api.patch(url, data),
  delete: (url) => api.delete(url),
};

export default apiService;