import { NavLink } from "react-router-dom";

export default function Sidebar({ items, brandLabel }) {
  return (
    <aside className="sidebar">
      <div className="sidebar-brand">{brandLabel}</div>
      <nav className="sidebar-nav">
        {items.map((item) => (
          <NavLink
            key={item.to}
            to={item.to}
            className={({ isActive }) =>
              "sidebar-link" + (isActive ? " active" : "")
            }
            end={item.end}
          >
            <item.icon size={18} />
            {item.label}
          </NavLink>
        ))}
      </nav>
    </aside>
  );
}