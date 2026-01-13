import { Task } from "@/types/task";
import { formatRelative } from "date-fns";

interface ActiveReminder {
  timerId: number;
  task: Task;
  dueTime: Date;
}

// Store active reminders with their timeoutIds
const activeReminders = new Map<string, ActiveReminder>();

// Request notification permission
export const requestNotificationPermission = (): Promise<boolean> => {
  if (!('Notification' in window)) {
    console.log('This browser does not support notifications');
    return Promise.resolve(false);
  }

  if (Notification.permission === 'granted') {
    return Promise.resolve(true);
  }

  if (Notification.permission !== 'denied') {
    return Notification.requestPermission().then(permission => {
      return permission === 'granted';
    });
  }

  return Promise.resolve(false);
};

// Schedule a reminder for a task
export const scheduleReminder = (task: Task): void => {
  if (!task.dueDate || !task.reminderTime) return;

  // Clear any existing reminder for this task
  clearReminder(task.id.toString());

  const [hours, minutes] = task.reminderTime.split(':').map(Number);
  const dueDate = new Date(task.dueDate);
  dueDate.setHours(hours, minutes, 0, 0);

  // Don't schedule if the time has already passed
  if (dueDate <= new Date()) return;

  // Calculate ms until the reminder should trigger
  const timeUntilDue = dueDate.getTime() - Date.now();

  // Schedule the notification
  const timerId = window.setTimeout(() => {
    showNotification(task);
    activeReminders.delete(task.id.toString());
  }, timeUntilDue);

  // Store the active reminder
  activeReminders.set(task.id.toString(), {
    timerId,
    task,
    dueTime: dueDate
  });
};

// Show a notification for a task
export const showNotification = (task: Task): void => {
  // Try to use the Notification API if allowed
  if (Notification.permission === 'granted') {
    const relativeTime = formatRelative(new Date(), new Date());
    
    const notification = new Notification('Task Reminder', {
      body: `${task.title} is due ${relativeTime}`,
      icon: '/favicon.ico'
    });

    notification.onclick = () => {
      window.focus();
      notification.close();
    };

    // Play a sound
    const audio = new Audio('/notification-sound.mp3');
    audio.play().catch(err => console.log('Failed to play sound', err));
  }

  // We'll also show an in-app notification using the toast system
  // This happens via the event listener in NotificationSystem.tsx
  const event = new CustomEvent('task-reminder', { 
    detail: { task } 
  });
  window.dispatchEvent(event);
};

// Clear a scheduled reminder
export const clearReminder = (taskId: string): void => {
  const reminder = activeReminders.get(taskId);
  if (reminder) {
    clearTimeout(reminder.timerId);
    activeReminders.delete(taskId);
  }
};

// Check for any due reminders (useful when the app starts)
export const checkReminders = (tasks: Task[]): void => {
  tasks.forEach(task => {
    if (!task.completed && task.dueDate && task.reminderTime) {
      scheduleReminder(task);
    }
  });
};

// Get active reminders for debugging/display
export const getActiveReminders = (): ActiveReminder[] => {
  return Array.from(activeReminders.values());
};
