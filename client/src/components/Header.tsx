import { useTheme } from "@/hooks/ThemeProvider";
import { useLocation } from "wouter";
import { useEffect, useState } from "react";
import { Button } from "./ui/button";
import { useToast } from "@/hooks/use-toast";

export default function Header() {
  const { theme, toggleTheme } = useTheme();
  const [, setLocation] = useLocation();
  const { toast } = useToast();
  const [user, setUser] = useState<{ username?: string; database?: string } | null>(null);
  
  useEffect(() => {
    const userStr = localStorage.getItem('user');
    if (userStr) {
      try {
        setUser(JSON.parse(userStr));
      } catch (e) {
        console.error('Error parsing user data:', e);
      }
    }
  }, []);
  
  const handleLogout = () => {
    localStorage.removeItem('user');
    toast({
      title: 'Logged out',
      description: 'You have been logged out successfully',
    });
    setLocation('/login');
  };
  
  return (
    <header className="bg-white shadow-sm dark:bg-gray-800 transition-colors duration-200">
      <div className="max-w-3xl mx-auto px-4 py-4 flex items-center justify-between">
        <div className="flex items-center">
          <i className="ri-todo-line text-primary text-2xl mr-2"></i>
          <h1 className="text-xl font-bold text-gray-800 dark:text-white">TaskMaster</h1>
          
          {user && (
            <div className="ml-4 text-sm text-gray-600 dark:text-gray-300">
              <span className="font-medium">{user.username}</span>
              {user.database && (
                <span className="ml-1">| DB: {user.database}</span>
              )}
            </div>
          )}
        </div>
        
        <div className="flex items-center space-x-2">
          {user && (
            <Button 
              variant="outline" 
              size="sm" 
              onClick={handleLogout}
              className="mr-2"
            >
              Logout
            </Button>
          )}
          
          <button 
            onClick={toggleTheme}
            className="p-2 rounded-full hover:bg-gray-100 dark:hover:bg-gray-700 focus:outline-none focus:ring-2 focus:ring-primary dark:focus:ring-primary transition-colors"
            aria-label="Toggle dark mode"
          >
            {theme === 'light' ? (
              <i className="ri-sun-line text-xl text-yellow-500"></i>
            ) : (
              <i className="ri-moon-line text-xl text-blue-300"></i>
            )}
          </button>
        </div>
      </div>
    </header>
  );
}
