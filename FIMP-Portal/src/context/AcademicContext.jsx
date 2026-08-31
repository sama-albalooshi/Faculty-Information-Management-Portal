import { createContext, useContext, useEffect, useState } from "react";
import academicService from "../services/academicService";
import { useAuth } from "./AuthContext";

const AcademicContext = createContext(null);

export function AcademicProvider({ children }) {
  const { user } = useAuth();
  const [current, setCurrent] = useState(null);

  useEffect(() => {
    if (user) {
      academicService.getCurrent().then((res) => setCurrent(res.data)).catch(() => setCurrent(null));
    }
  }, [user]);

  return (
    <AcademicContext.Provider value={{ current }}>
      {children}
    </AcademicContext.Provider>
  );
}

export const useAcademic = () => useContext(AcademicContext);