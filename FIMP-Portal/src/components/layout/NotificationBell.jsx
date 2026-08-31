import { useState, useEffect, useRef } from "react";
import { Bell } from "lucide-react";
import notificationsService from "../../services/notificationsService";

export default function NotificationBell() {
  const [notifications, setNotifications] = useState([]);
  const [open, setOpen] = useState(false);
  const [position, setPosition] = useState({ top: 0, right: 0 });
  const triggerRef = useRef(null);
  const dropdownRef = useRef(null);

  const unreadCount = notifications.filter((n) => !n.isRead).length;

  useEffect(() => {
    load();
    const interval = setInterval(load, 30000);
    return () => clearInterval(interval);
  }, []);

  useEffect(() => {
    const handleClickOutside = (e) => {
      if (
        dropdownRef.current && !dropdownRef.current.contains(e.target) &&
        triggerRef.current && !triggerRef.current.contains(e.target)
      ) {
        setOpen(false);
      }
    };
    document.addEventListener("mousedown", handleClickOutside);
    return () => document.removeEventListener("mousedown", handleClickOutside);
  }, []);

  const load = () => {
    notificationsService.getMine().then((res) => setNotifications(res.data)).catch(() => {});
  };

  const handleOpen = () => {
    if (!open && triggerRef.current) {
      const rect = triggerRef.current.getBoundingClientRect();
      setPosition({
        top: rect.bottom + 8,
        right: window.innerWidth - rect.right,
      });
    }
    setOpen((o) => !o);
  };

  const handleNotificationClick = async (n) => {
    if (!n.isRead) {
      await notificationsService.markAsRead(n.id);
      load();
    }
  };

  const handleMarkAllRead = async () => {
    await notificationsService.markAllAsRead();
    load();
  };

  return (
    <>
      <button className="bell-trigger" onClick={handleOpen} ref={triggerRef}>
        <Bell size={18} />
        {unreadCount > 0 && <span className="bell-badge">{unreadCount}</span>}
      </button>

      {open && (
        <div
          className="bell-dropdown"
          ref={dropdownRef}
          style={{ top: position.top, right: position.right }}
        >
          <div className="bell-dropdown-header">
            <span>Notifications</span>
            {unreadCount > 0 && (
              <button className="bell-mark-all" onClick={handleMarkAllRead}>Mark all as read</button>
            )}
          </div>

          {notifications.length === 0 ? (
            <div className="bell-empty">No notifications yet</div>
          ) : (
            <div className="bell-list">
              {notifications.map((n) => (
                <div
                  key={n.id}
                  className={`bell-item ${!n.isRead ? "unread" : ""}`}
                  onClick={() => handleNotificationClick(n)}
                >
                  <p className="bell-item-message">{n.message}</p>
                  <span className="bell-item-date">{new Date(n.createDate).toLocaleString()}</span>
                </div>
              ))}
            </div>
          )}
        </div>
      )}
    </>
  );
}