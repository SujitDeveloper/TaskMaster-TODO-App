import { format, isToday, isYesterday, isTomorrow, parseISO } from 'date-fns';

// Format a date string for display
export const formatDate = (dateString: string): string => {
  const date = new Date(dateString);
  return date.toLocaleDateString('en-US', {
    year: 'numeric',
    month: 'short',
    day: 'numeric'
  });
};

// Format a time string for display (12-hour format)
export const formatTime = (timeString: string): string => {
  const date = new Date(timeString);
  return date.toLocaleTimeString('en-US', {
    hour: '2-digit',
    minute: '2-digit',
    hour12: true
  });
};

// Get today's date in YYYY-MM-DD format for date inputs
export const getTodayString = (): string => {
  const today = new Date();
  return today.toISOString().split('T')[0];
};

// Check if a task is overdue
export const isOverdue = (dueDate?: string, reminderTime?: string): boolean => {
  if (!dueDate) return false;
  
  const now = new Date();
  const taskDate = parseISO(dueDate);
  
  if (reminderTime) {
    const [hours, minutes] = reminderTime.split(':').map(Number);
    taskDate.setHours(hours, minutes, 0, 0);
  } else {
    taskDate.setHours(23, 59, 59, 999); // End of the day
  }
  
  return taskDate < now;
};
