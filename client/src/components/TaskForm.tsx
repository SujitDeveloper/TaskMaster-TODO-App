import { useForm } from "react-hook-form";
import { useState } from "react";
import { TaskFormData } from "@/types/task";
import { getTodayString } from "@/utils/date-utils";
import { useToast } from "@/hooks/use-toast";

interface TaskFormProps {
  onSubmit: (data: TaskFormData) => void;
}

const TaskForm: React.FC<TaskFormProps> = ({ onSubmit }) => {
  const { register, handleSubmit, reset, formState: { errors } } = useForm<TaskFormData>();
  const { toast } = useToast();

  const submitForm = async (data: TaskFormData) => {
    try {
      await onSubmit(data);
      reset();
      toast({
        title: "Success",
        description: "Task created successfully",
      });
    } catch (error) {
      toast({
        title: "Error",
        description: "Failed to create task",
        variant: "destructive",
      });
    }
  };

  return (
    <div className="bg-white dark:bg-gray-800 rounded-lg shadow-md p-4 mb-6 transition-colors duration-200">
      <h2 className="text-lg font-semibold mb-3 text-gray-800 dark:text-white">Add New Task</h2>
      
      <form className="space-y-4" onSubmit={handleSubmit(submitForm)}>
        <div>
          <label htmlFor="title" className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">
            Task Title
          </label>
          <input 
            id="title"
            type="text" 
            className="w-full px-3 py-2 border border-gray-300 dark:border-gray-600 rounded-md shadow-sm focus:outline-none focus:ring-2 focus:ring-primary dark:focus:ring-primary focus:border-transparent bg-white dark:bg-gray-700 text-gray-900 dark:text-white transition-colors" 
            placeholder="What needs to be done?" 
            {...register("title", { required: "Task title is required" })}
          />
          {errors.title && (
            <p className="mt-1 text-sm text-red-500">{errors.title.message}</p>
          )}
        </div>
        
        <div className="flex flex-col sm:flex-row gap-4">
          <div className="flex-1">
            <label htmlFor="dueDate" className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">
              Due Date
            </label>
            <input 
              id="dueDate"
              type="date" 
              min={getTodayString()}
              className="w-full px-3 py-2 border border-gray-300 dark:border-gray-600 rounded-md shadow-sm focus:outline-none focus:ring-2 focus:ring-primary dark:focus:ring-primary focus:border-transparent bg-white dark:bg-gray-700 text-gray-900 dark:text-white transition-colors"
              {...register("dueDate")}
            />
          </div>
          
          <div className="flex-1">
            <label htmlFor="reminderTime" className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">
              Reminder Time
            </label>
            <input 
              id="reminderTime"
              type="time" 
              className="w-full px-3 py-2 border border-gray-300 dark:border-gray-600 rounded-md shadow-sm focus:outline-none focus:ring-2 focus:ring-primary dark:focus:ring-primary focus:border-transparent bg-white dark:bg-gray-700 text-gray-900 dark:text-white transition-colors"
              {...register("reminderTime")}
            />
          </div>
        </div>
        
        <div>
          <label htmlFor="description" className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">
            Description (Optional)
          </label>
          <textarea 
            id="description"
            className="w-full px-3 py-2 border border-gray-300 dark:border-gray-600 rounded-md shadow-sm focus:outline-none focus:ring-2 focus:ring-primary dark:focus:ring-primary focus:border-transparent bg-white dark:bg-gray-700 text-gray-900 dark:text-white transition-colors" 
            rows={2} 
            placeholder="Add details about your task"
            {...register("description")}
          ></textarea>
        </div>
        
        <div className="flex items-center justify-end">
          <button 
            type="submit" 
            className="inline-flex items-center px-4 py-2 bg-primary text-white font-medium rounded-md hover:bg-opacity-90 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-primary dark:focus:ring-primary transition-colors"
          >
            <i className="ri-add-line mr-1"></i>
            Add Task
          </button>
        </div>
      </form>
    </div>
  );
};

export default TaskForm;
