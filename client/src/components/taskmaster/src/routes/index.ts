import { Router, Express } from 'express';
import IndexController from '../controllers';

const router = Router();
const indexController = new IndexController();

export function setRoutes(app: Express) {
  app.use('/', router);

  router.get('/', indexController.getHome);
  router.get('/status', indexController.getStatus);
  // Add more routes as needed
}