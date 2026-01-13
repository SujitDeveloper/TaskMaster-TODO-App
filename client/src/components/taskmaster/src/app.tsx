import * as React from 'react';
import { TaskForm } from './components/TaskForm';
import './styles.css';

const App: React.FC = () => {
  return (
    <div className="app">
      <header>
        <h1>TaskMaster</h1>
      </header>
      <main>
        <TaskForm />
      </main>
    </div>
  );
};

export default App;