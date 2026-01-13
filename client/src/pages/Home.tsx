import React from 'react';
import { useTasks } from '@/hooks/use-tasks';
import TaskForm from '@/components/TaskForm';
import TaskList from '@/components/TaskList';
import Footer from '@/components/Footer';
import Header from "@/components/Header";
import EditTaskModal from "@/components/EditTaskModal";
import ConfirmDeleteModal from "@/components/ConfirmDeleteModal";
import NotificationSystem from "@/components/NotificationSystem";
import { checkReminders, requestNotificationPermission } from "@/lib/reminder";
import { useEffect } from "react";

const Home: React.FC = () => {
  const {
    tasks,
    allTasks,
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
  } = useTasks();

  // Initialize notification permission and check reminders on component mount
  useEffect(() => {
    const initializeApp = async () => {
      await requestNotificationPermission();
      checkReminders(allTasks);
    };

    initializeApp();
  }, [allTasks]);

  return (
    <div className="min-h-screen flex flex-col bg-gray-50 text-gray-900 transition-colors duration-200 dark:bg-gray-900 dark:text-gray-100">
      <Header />
      
      <main className="flex-grow max-w-3xl w-full mx-auto px-4 py-6">
        <h1 className="text-3xl font-bold text-center mb-8 text-gray-800 dark:text-white">
          TaskMaster
        </h1>
        
        <TaskForm onSubmit={addTask} />
        
        <TaskList
          tasks={tasks}
          onToggleComplete={toggleTaskComplete}
          onDelete={deleteTask}
          onUpdate={updateTask}
        />
      </main>
      
      <Footer 
        activeTasks={allTasks.filter(t => !t.completed).length} 
        onClearCompleted={clearCompletedTasks} 
      />

      <NotificationSystem />
      
      {editingTask && (
        <EditTaskModal 
          task={editingTask} 
          onClose={() => setEditingTask(null)} 
          onUpdate={(data) => {
            updateTask(editingTask.id, data);
            setEditingTask(null);
          }} 
        />
      )}
      
      {deletingTaskId && (
        <ConfirmDeleteModal 
          onConfirm={() => {
            deleteTask(deletingTaskId);
            setDeletingTaskId(null);
          }} 
          onCancel={() => setDeletingTaskId(null)} 
        />
      )}
    </div>
  );
};

export default Home;
