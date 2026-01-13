import axios from 'axios';

const API_URL = 'http://localhost:5001/api/tasks';

export interface Task {
  id?: number;
  title: string;
  description?: string;
  dueDate?: Date;
  reminderTime?: string;
}

export const taskService = {
  async createTask(task: Task): Promise<number> {
    console.log('Creating task:', task);
    const response = await axios.post<{ id: number }>(API_URL, task);
    console.log('Task creation response:', response.data);
    return response.data.id;
  },

  async getAllTasks(): Promise<Task[]> {
    const response = await axios.get<Task[]>(API_URL);
    return response.data;
  },

  async getTaskById(id: number): Promise<Task> {
    const response = await axios.get<Task>(`${API_URL}/${id}`);
    return response.data;
  },

  async updateTask(id: number, task: Partial<Task>): Promise<void> {
    await axios.put(`${API_URL}/${id}`, task);
  },

  async deleteTask(id: number): Promise<void> {
    await axios.delete(`${API_URL}/${id}`);
  }
}; 