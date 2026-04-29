import { NavLink, Outlet } from "react-router-dom";
import { useNotifications } from "../context/NotificationContext";

function NotificationTray() {
  const { notifications, dismissNotification } = useNotifications();

  if (!notifications.length) {
    return null;
  }

  return (
    <div className="notification-tray">
      {notifications.map((notification) => (
        <button
          key={notification.id}
          className={`notification notification--${notification.type}`}
          onClick={() => dismissNotification(notification.id)}
          type="button"
        >
          <span>{notification.message}</span>
          <span className="notification__dismiss">Dismiss</span>
        </button>
      ))}
    </div>
  );
}

export default function AppShell() {
  return (
    <div className="app-shell">
      <NotificationTray />
      <header className="topbar">
        <div>
          <p className="eyebrow">VarStreet Take-Home</p>
          <h1>Project Task Board</h1>
        </div>
        <nav className="topbar__nav">
          <NavLink
            to="/"
            className={({ isActive }) =>
              isActive ? "nav-link nav-link--active" : "nav-link"
            }
          >
            Dashboard
          </NavLink>
          <NavLink
            to="/projects"
            className={({ isActive }) =>
              isActive ? "nav-link nav-link--active" : "nav-link"
            }
          >
            Projects
          </NavLink>
        </nav>
      </header>

      <main className="page-shell">
        <Outlet />
      </main>
    </div>
  );
}
