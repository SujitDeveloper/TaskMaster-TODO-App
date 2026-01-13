import { drizzle } from "drizzle-orm/mysql2";
import mysql from "mysql2/promise";
import * as schema from "@shared/schema";

if (!process.env.DATABASE_URL) {
  throw new Error("DATABASE_URL environment variable is required");
}

let db: ReturnType<typeof drizzle>;

export async function initDB() {
  const connection = await mysql.createConnection(process.env.DATABASE_URL!);
  db = drizzle(connection, { schema, mode: "default" });
  return db;
}

export function getDB() {
  if (!db) {
    throw new Error("Database not initialized. Call initDB() first.");
  }
  return db;
}