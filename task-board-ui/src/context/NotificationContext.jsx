import { createContext, useContext, useState } from "react";

const NotificationContext = createContext(null);

function createNotificationId() {
  if (typeof crypto !== "undefined" && crypto.randomUUID) {
    return crypto.randomUUID();
  }

  return `${Date.now()}-${Math.random()}`;
}

export function NotificationProvider({ children }) {
  const [notifications, setNotifications] = useState([]);

  function dismissNotification(id) {
    setNotifications((current) => current.filter((item) => item.id !== id));
  }

  function pushNotification(message, type = "success") {
    const id = createNotificationId();
    const notification = { id, message, type };

    setNotifications((current) => [...current, notification]);
    window.setTimeout(() => dismissNotification(id), 4000);
  }

  return (
    <NotificationContext.Provider
      value={{
        notifications,
        pushNotification,
        dismissNotification,
      }}
    >
      {children}
    </NotificationContext.Provider>
  );
}

export function useNotifications() {
  const context = useContext(NotificationContext);

  if (!context) {
    throw new Error("useNotifications must be used inside NotificationProvider.");
  }

  return context;
}
