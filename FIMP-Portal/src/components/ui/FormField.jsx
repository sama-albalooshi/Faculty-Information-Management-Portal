export default function FormField({ label, children, hint }) {
  return (
    <div className="form-field">
      <label>{label}</label>
      {children}
      {hint && <p className="form-hint">{hint}</p>}
    </div>
  );
}