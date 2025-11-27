using System;
using System.Data.SQLite;
using System.IO;

public static class DatabaseHelper
{
    private static string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Pillplanner.db");  // Путь к базе данных в каталоге приложения
    private static string connectionString = "Data Source=" + dbPath + ";Version=3;";

    // Метод для инициализации базы данных
    public static void InitializeDatabase()
    {
        // Проверяем, существует ли база данных
        if (!File.Exists(dbPath))
        {
            SQLiteConnection.CreateFile(dbPath);  // Создаем файл базы данных

            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                // SQL запрос для создания таблиц
                string createUsersTable = @"
                    CREATE TABLE Users (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Username TEXT NOT NULL UNIQUE,
                        Password TEXT NOT NULL
                    );";

                string createPillsTable = @"
                    CREATE TABLE Pills (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        UserId INTEGER NOT NULL,
                        PillName TEXT NOT NULL,
                        PillDateTime TEXT NOT NULL,
                        Dosage TEXT,
                        FOREIGN KEY(UserId) REFERENCES Users(Id)
                    );";

                // Создание таблиц
                using (var cmd = new SQLiteCommand(createUsersTable, conn))
                {
                    cmd.ExecuteNonQuery();
                }
                using (var cmd = new SQLiteCommand(createPillsTable, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }

    public static SQLiteConnection GetConnection()
    {
        return new SQLiteConnection(connectionString);
    }
}
