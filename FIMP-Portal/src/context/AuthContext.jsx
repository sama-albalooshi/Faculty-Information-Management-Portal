import { createContext, useContext, useState, useEffect } from "react";
import api from "../services/api";

const AuthContext = createContext(null);

const DEV_MODE = false;

const MOCK_USERS = {
  Faculty: { id: 1, fullName: "Dr. Sara Ahmed", email: "sara.ahmed@uob.edu.bh", role: "Faculty", department: "Information Technology" },
  Administrator: { id: 2, fullName: "Fatima Al-Khalifa", email: "fatima.k@uob.edu.bh", role: "Administrator", department: "IT College" },
  Dean: { id: 3, fullName: "Dr. Ali Mansour", email: "ali.mansour@uob.edu.bh", role: "Dean", department: "IT College" },
};

export function AuthProvider({ children }) {
  const [user, setUser] = useState(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const storedUser = localStorage.getItem("fimp_user");
    if (storedUser) setUser(JSON.parse(storedUser));
    setLoading(false);
  }, []);

  const login = async (email, password) => {
    if (DEV_MODE) {
      let role = "Faculty";
      if (email.toLowerCase().includes("admin")) role = "Administrator";
      else if (email.toLowerCase().includes("dean")) role = "Dean";

      const mockUser = MOCK_USERS[role];
      localStorage.setItem("fimp_token", "dev-fake-token");
      localStorage.setItem("fimp_user", JSON.stringify(mockUser));
      setUser(mockUser);
      return mockUser;
    }

    const { data } = await api.post("/auth/login", { email, password });
    localStorage.setItem("fimp_token", data.token);
    localStorage.setItem("fimp_user", JSON.stringify(data.user));
    setUser(data.user);
    return data.user;
  };

  const logout = () => {
    localStorage.removeItem("fimp_token");
    localStorage.removeItem("fimp_user");
    setUser(null);
  };
  const updateUser = (updates) => {
  setUser((prev) => {
    const updated = { ...prev, ...updates };
    localStorage.setItem("fimp_user", JSON.stringify(updated));
    return updated;
  });
};

  return (
  <AuthContext.Provider value={{ user, login, logout, updateUser, loading }}>
    {children}
  </AuthContext.Provider>
  );
}

export const useAuth = () => useContext(AuthContext);