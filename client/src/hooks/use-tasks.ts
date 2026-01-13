import { useState, useEffect } from "react";
import { Task, TaskFilter, TaskFormData } from "@/types/task";
import { useToast } from "@/hooks/use-toast";
import { scheduleReminder, clearReminder } from "@/lib/reminder";

export function useTasks() {
  const [tasks, setTasks] = useState<Task[]>([]);
  const [filter, setFilter] = useState<TaskFilter>("all");
  const [editingTask, setEditingTask] = useState<Task | null>(null);
  const [deletingTaskId, setDeletingTaskId] = useState<number | null>(null);
  const { toast } = useToast();

  // Fetch tasks from the API
  const fetchTasks = async () => {
    try {
      const response = await fetch('/api/tasks');
      if (!response.ok) {
        throw new Error('Failed to fetch tasks');
      }
      const data = await response.json();
      setTasks(data);
    } catch (error) {
      console.error('Error fetching tasks:', error);
      toast({
        title: 'Error',
        description: 'Failed to fetch tasks',
        variant: 'destructive',
      });
    }
  };

  // Load tasks when component mounts
  useEffect(() => {
    fetchTasks();
  }, []);

  // Filter tasks based on the current filter
  const filteredTasks = tasks.filter(task => {
    if (filter === "all") return true;
    if (filter === "active") return !task.completed;
    if (filter === "completed") return task.completed;
    return true;
  });

  // Add a new task
  const addTask = async (data: TaskFormData) => {
    try {
      const response = await fetch('/api/tasks', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify(data),
      });

      if (!response.ok) {
        throw new Error('Failed to create task');
      }

      const newTask = await response.json();
      await fetchTasks(); // Refresh the task list
      
      toast({
        title: "Task Added",
        description: "Your task has been added successfully",
      });
    } catch (error) {
      console.error('Error creating task:', error);
      toast({
        title: 'Error',
        description: 'Failed to create task',
        variant: 'destructive',
      });
    }
  };

  // Toggle task completion
  const toggleTaskComplete = async (id: number) => {
    try {
      const task = tasks.find(t => t.id === id);
      if (!task) return;

      const response = await fetch(`/api/tasks/${id}`, {
        method: 'PUT',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({
          completed: !task.completed
        }),
      });

      if (!response.ok) {
        throw new Error('Failed to update task');
      }

      await fetchTasks(); // Refresh the task list
      
      toast({
        title: "Task Updated",
        description: `Task marked as ${!task.completed ? 'completed' : 'incomplete'}`,
      });
    } catch (error) {
      console.error('Error updating task:', error);
      toast({
        title: 'Error',
        description: 'Failed to update task',
        variant: 'destructive',
      });
    }
  };

  // Delete a task
  const deleteTask = async (id: number) => {
    try {
      const response = await fetch(`/api/tasks/${id}`, {
        method: 'DELETE',
      });

      if (!response.ok) {
        throw new Error('Failed to delete task');
      }

      await fetchTasks(); // Refresh the task list
      toast({
        title: "Task Deleted",
        description: "Your task has been deleted successfully",
      });
    } catch (error) {
      console.error('Error deleting task:', error);
      toast({
        title: 'Error',
        description: 'Failed to delete task',
        variant: 'destructive',
      });
    }
  };

  // Update a task
  const updateTask = async (id: number, data: Partial<TaskFormData>) => {
    try {
      const response = await fetch(`/api/tasks/${id}`, {
        method: 'PUT',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({
          ...data,
          // Ensure we send null for empty descriptions
          description: data.description === '' ? null : data.description
        }),
      });

      if (!response.ok) {
        throw new Error('Failed to update task');
      }

      await fetchTasks(); // Refresh the task list
      
      toast({
        title: "Task Updated",
        description: "Your task has been updated successfully",
      });
    } catch (error) {
      console.error('Error updating task:', error);
      toast({
        title: 'Error',
        description: 'Failed to update task',
        variant: 'destructive',
      });
    }
  };

  // Clear completed tasks
  const clearCompletedTasks = async () => {
    try {
      const completedTasks = tasks.filter(task => task.completed);
      await Promise.all(completedTasks.map(task => deleteTask(task.id)));
      toast({
        title: "Completed Tasks Cleared",
        description: "All completed tasks have been removed",
      });
    } catch (error) {
      console.error('Error clearing completed tasks:', error);
      toast({
        title: 'Error',
        description: 'Failed to clear completed tasks',
        variant: 'destructive',
      });
    }
  };

  return {
    tasks: filteredTasks,
    allTasks: tasks,
    filter,
    setFilter,
    addTask,
    toggleTaskComplete,
    deleteTask,
    updateTask,
    clearCompletedTasks,
    editingTask,
    setEditingTask,
    deletingTaskId,
    setDeletingTaskId
  };
}
