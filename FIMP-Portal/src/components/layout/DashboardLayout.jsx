import Sidebar from "./Sidebar";
import Topbar from "./Topbar";

export default function DashboardLayout({ navItems, brandLabel, pageTitle, children }) {
  return (
    <div className="dashboard-shell">
      <Sidebar items={navItems} brandLabel={brandLabel} />
      <div className="main-area">
        <Topbar title={pageTitle} />
        <div className="page-content">{children}</div>
      </div>
    </div>
  );
}