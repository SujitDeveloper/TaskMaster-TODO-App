# TaskMaster Project

## Overview
TaskMaster is a TypeScript-based application that provides a structured way to manage tasks. It utilizes a MySQL database for data persistence and employs the drizzle ORM for database interactions.

## Project Structure
```
taskmaster
├── src
│   ├── db
│   │   └── db.ts
│   ├── app.ts
│   ├── controllers
│   │   └── index.ts
│   ├── routes
│   │   └── index.ts
│   ├── services
│   │   └── index.ts
│   └── types
│       └── index.ts
├── package.json
├── tsconfig.json
└── README.md
```

## Installation

1. Clone the repository:
   ```
   git clone <repository-url>
   cd taskmaster
   ```

2. Install dependencies:
   ```
   npm install
   ```

3. Set up your environment variables:
   Create a `.env` file in the root directory and add your database connection string:
   ```
   DATABASE_URL=mysql://user:password@localhost:3306/database_name
   ```

## Usage

1. Start the application:
   ```
   npm start
   ```

2. Access the application at `http://localhost:3000`.

## Development

- To run TypeScript in watch mode:
  ```
  npm run dev
  ```

- To run tests:
  ```
  npm test
  ```

## Contributing
Contributions are welcome! Please open an issue or submit a pull request for any enhancements or bug fixes.

## License
This project is licensed under the MIT License. See the LICENSE file for details.