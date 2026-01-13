import React, { useState } from 'react';
import { taskService, Task } from '../services/taskService';

export const TaskForm: React.FC = () => {
  const [task, setTask] = useState<Task>({
    title: '',
    description: '',
    dueDate: undefined,
    reminderTime: ''
  });
  const [error, setError] = useState<string>('');
  const [success, setSuccess] = useState<string>('');

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setSuccess('');

    try {
      console.log('Submitting task:', task);
      const taskId = await taskService.createTask(task);
      console.log('Task created with ID:', taskId);
      setSuccess('Task created successfully!');
      setTask({
        title: '',
        description: '',
        dueDate: undefined,
        reminderTime: ''
      });
    } catch (err) {
      console.error('Error creating task:', err);
      setError('Failed to create task. Please try again.');
    }
  };

  const handleChange = (e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement>) => {
    const { name, value } = e.target;
    setTask(prev => ({
      ...prev,
      [name]: value
    }));
  };

  return (
    <form onSubmit={handleSubmit} className="task-form">
      <h2>Create New Task</h2>
      
      {error && <div className="error">{error}</div>}
      {success && <div className="success">{success}</div>}

      <div className="form-group">
        <label htmlFor="title">Title *</label>
        <input
          type="text"
          id="title"
          name="title"
          value={task.title}
          onChange={handleChange}
          required
        />
      </div>

      <div className="form-group">
        <label htmlFor="description">Description</label>
        <textarea
          id="description"
          name="description"
          value={task.description}
          onChange={handleChange}
        />
      </div>

      <div className="form-group">
        <label htmlFor="dueDate">Due Date</label>
        <input
          type="date"
          id="dueDate"
          name="dueDate"
          value={task.dueDate ? new Date(task.dueDate).toISOString().split('T')[0] : ''}
          onChange={handleChange}
        />
      </div>

      <div className="form-group">
        <label htmlFor="reminderTime">Reminder Time</label>
        <input
          type="time"
          id="reminderTime"
          name="reminderTime"
          value={task.reminderTime}
          onChange={handleChange}
        />
      </div>

      <button type="submit">Create Task</button>
    </form>
  );
}; 