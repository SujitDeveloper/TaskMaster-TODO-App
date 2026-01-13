import { Task } from "@/types/task";
import { formatDate, formatTime, isOverdue } from "@/utils/date-utils";
import { motion } from "framer-motion";

interface TaskItemProps {
  task: Task;
  onToggleComplete: (taskId: string) => void;
  onEdit: (task: Task) => void;
  onDelete: (taskId: string) => void;
}

export default function TaskItem({ 
  task, 
  onToggleComplete, 
  onEdit, 
  onDelete 
}: TaskItemProps) {
  const isTaskOverdue = isOverdue(task.dueDate, task.reminderTime);
  
  return (
    <motion.div 
      initial={{ opacity: 0, y: -10 }}
      animate={{ opacity: 1, y: 0 }}
      exit={{ opacity: 0, y: -10 }}
      transition={{ duration: 0.3 }}
      className={`task-item bg-white dark:bg-gray-800 rounded-lg shadow-md p-4 transition-all duration-200 hover:shadow-lg ${
        task.completed ? "opacity-70" : ""
      }`}
    >
      <div className="flex items-start gap-3">
        <div className="pt-0.5">
          <button 
            onClick={() => onToggleComplete(task.id)}
            className={`w-6 h-6 rounded-full border-2 ${
              task.completed 
                ? "border-primary bg-primary" 
                : "border-gray-300 dark:border-gray-600"
            } flex items-center justify-center hover:border-primary dark:hover:border-primary focus:outline-none focus:ring-2 focus:ring-primary dark:focus:ring-primary cursor-pointer transition-colors`}
            aria-label={task.completed ? "Mark task as incomplete" : "Mark task as complete"}
          >
            <i className={`ri-check-line text-white ${task.completed ? "block" : "hidden"}`}></i>
          </button>
        </div>
        
        <div className="flex-1">
          <div className="flex items-start justify-between gap-4">
            <h3 className={`font-medium text-gray-900 dark:text-white text-base break-words ${
              task.completed ? "line-through" : ""
            }`}>
              {task.title}
            </h3>
            
            <div className="flex items-center space-x-1">
              <button 
                onClick={() => onEdit(task)}
                className="p-1.5 text-gray-500 hover:text-primary dark:text-gray-400 dark:hover:text-primary rounded-full hover:bg-gray-100 dark:hover:bg-gray-700 focus:outline-none focus:ring-2 focus:ring-primary dark:focus:ring-primary transition-colors"
                aria-label="Edit task"
              >
                <i className="ri-pencil-line text-lg"></i>
              </button>
              <button 
                onClick={() => onDelete(task.id)}
                className="p-1.5 text-gray-500 hover:text-red-500 rounded-full hover:bg-gray-100 dark:hover:bg-gray-700 focus:outline-none focus:ring-2 focus:ring-red-500 transition-colors"
                aria-label="Delete task"
              >
                <i className="ri-delete-bin-line text-lg"></i>
              </button>
            </div>
          </div>
          
          {task.description && (
            <p className={`text-sm text-gray-600 dark:text-gray-300 mt-1 ${
              task.completed ? "line-through" : ""
            }`}>
              {task.description}
            </p>
          )}
          
          {(task.dueDate || task.reminderTime) && (
            <div className="mt-3 flex flex-wrap items-center gap-2 text-xs text-gray-500 dark:text-gray-400">
              {task.dueDate && (
                <div className={`flex items-center gap-1 bg-gray-100 dark:bg-gray-700 px-2 py-1 rounded-md ${
                  isTaskOverdue && !task.completed ? "text-red-500" : ""
                }`}>
                  <i className="ri-calendar-line"></i>
                  <span>{formatDate(task.dueDate)}</span>
                </div>
              )}
              
              {task.reminderTime && (
                <div className={`flex items-center gap-1 bg-gray-100 dark:bg-gray-700 px-2 py-1 rounded-md ${
                  !task.completed ? "text-amber-500" : ""
                }`}>
                  <i className="ri-alarm-line"></i>
                  <span>{formatTime(task.reminderTime)}</span>
                </div>
              )}
            </div>
          )}
        </div>
      </div>
    </motion.div>
  );
}
