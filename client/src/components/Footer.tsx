interface FooterProps {
  activeTasks: number;
  onClearCompleted: () => void;
}

export default function Footer({ activeTasks, onClearCompleted }: FooterProps) {
  return (
    <footer className="bg-white dark:bg-gray-800 py-4 border-t border-gray-200 dark:border-gray-700 transition-colors duration-200">
      <div className="max-w-3xl mx-auto px-4 flex flex-col sm:flex-row items-center justify-between">
        <p className="text-sm text-gray-500 dark:text-gray-400 mb-2 sm:mb-0">
          TaskMaster &copy; {new Date().getFullYear()}
        </p>
        
        <div className="flex items-center space-x-4">
          <button 
            onClick={onClearCompleted}
            className="text-sm text-gray-500 dark:text-gray-400 hover:text-primary dark:hover:text-primary transition-colors"
          >
            Clear completed
          </button>
          
          <div className="text-sm text-gray-500 dark:text-gray-400">
            <span>{activeTasks}</span> tasks left
          </div>
        </div>
      </div>
    </footer>
  );
}
