using System.Data.SQLite;
using System.IO;

namespace MiniShop.Database
{
    public class DatabaseHelper
    {
        private static string dbFile = "MiniShop.db";
        private static string connectionString = $"Data Source={dbFile};Version=3;";

        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(connectionString);
        }

        public static void CreateDatabase()
        {
            if (!File.Exists(dbFile))
            {
                SQLiteConnection.CreateFile(dbFile);

                using (var conn = GetConnection())
                {
                    conn.Open();

                    string sql = @"
                    CREATE TABLE Products
                    (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        Price REAL NOT NULL,
                        Stock INTEGER NOT NULL
                    );";

                    SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}