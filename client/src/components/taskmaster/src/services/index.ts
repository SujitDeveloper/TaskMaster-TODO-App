import { getDB } from "../db/db";
import { SomeDataType } from "../types";

export async function fetchData(id: string): Promise<SomeDataType | null> {
  const db = getDB();
  const [rows] = await db.query("SELECT * FROM some_table WHERE id = ?", [id]);
  return rows.length > 0 ? rows[0] : null;
}

export async function createData(data: SomeDataType): Promise<void> {
  const db = getDB();
  await db.query("INSERT INTO some_table SET ?", data);
}

export async function updateData(id: string, data: Partial<SomeDataType>): Promise<void> {
  const db = getDB();
  await db.query("UPDATE some_table SET ? WHERE id = ?", [data, id]);
}

export async function deleteData(id: string): Promise<void> {
  const db = getDB();
  await db.query("DELETE FROM some_table WHERE id = ?", [id]);
}