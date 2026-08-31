import { Link } from "react-router-dom";

export default function Unauthorized() {
  return (
    <div className="login-page">
      <div className="login-card" style={{ textAlign: "center" }}>
        <h1>403</h1>
        <p className="login-subtitle">You are not authorized to access this page.</p>
        <Link to="/login">Return to Login</Link>
      </div>
    </div>
  );
}