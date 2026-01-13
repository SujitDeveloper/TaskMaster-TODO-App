import { useEffect, useState } from "react";
import { Task } from "@/types/task";
import { AnimatePresence, motion } from "framer-motion";

interface Notification {
  id: string;
  type: "success" | "warning" | "error" | "info";
  title: string;
  message: string;
}

export default function NotificationSystem() {
  const [notifications, setNotifications] = useState<Notification[]>([]);

  // Listen for task reminder events
  useEffect(() => {
    const handleTaskReminder = (event: Event) => {
      const { task } = (event as CustomEvent<{ task: Task }>).detail;
      
      addNotification({
        type: "warning",
        title: "Task Reminder",
        message: `${task.title} is due now`
      });
    };

    window.addEventListener("task-reminder", handleTaskReminder);
    
    return () => {
      window.removeEventListener("task-reminder", handleTaskReminder);
    };
  }, []);

  const addNotification = (notification: Omit<Notification, "id">) => {
    const id = Date.now().toString();
    setNotifications(prev => [...prev, { ...notification, id }]);
    
    // Auto remove after 5 seconds
    setTimeout(() => {
      removeNotification(id);
    }, 5000);
  };

  const removeNotification = (id: string) => {
    setNotifications(prev => prev.filter(notification => notification.id !== id));
  };

  return (
    <div className="fixed bottom-4 right-4 z-50 flex flex-col gap-3">
      <AnimatePresence>
        {notifications.map(notification => (
          <motion.div
            key={notification.id}
            initial={{ opacity: 0, x: 100 }}
            animate={{ opacity: 1, x: 0 }}
            exit={{ opacity: 0, x: 100 }}
            transition={{ duration: 0.3 }}
            className={`notification bg-white dark:bg-gray-800 rounded-lg shadow-lg p-4 max-w-sm w-full border-l-4 flex items-start ${
              notification.type === "success" ? "border-green-500" :
              notification.type === "warning" ? "border-amber-500" :
              notification.type === "error" ? "border-red-500" :
              "border-primary"
            }`}
          >
            <i className={`text-lg mr-3 mt-0.5 ${
              notification.type === "success" ? "ri-checkbox-circle-line text-green-500" :
              notification.type === "warning" ? "ri-alarm-warning-line text-amber-500" :
              notification.type === "error" ? "ri-error-warning-line text-red-500" :
              "ri-information-line text-primary"
            }`}></i>
            
            <div className="flex-1">
              <h4 className="font-medium text-gray-900 dark:text-white">{notification.title}</h4>
              <p className="text-sm text-gray-600 dark:text-gray-300">{notification.message}</p>
            </div>
            
            <button 
              onClick={() => removeNotification(notification.id)}
              className="text-gray-400 hover:text-gray-600 dark:hover:text-gray-200 p-1 rounded-full hover:bg-gray-100 dark:hover:bg-gray-700 focus:outline-none transition-colors" 
              aria-label="Close notification"
            >
              <i className="ri-close-line"></i>
            </button>
          </motion.div>
        ))}
      </AnimatePresence>
    </div>
  );
}
