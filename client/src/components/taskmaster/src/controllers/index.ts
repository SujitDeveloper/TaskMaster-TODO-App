import { Request, Response } from 'express';

class IndexController {
  public async getHome(_req: Request, res: Response): Promise<void> {
    res.send('Welcome to the TaskMaster API');
  }

  public async getStatus(_req: Request, res: Response): Promise<void> {
    res.json({ status: 'API is running' });
  }

  // Additional methods for handling other routes can be added here
}

export default IndexController;