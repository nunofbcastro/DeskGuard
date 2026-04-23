using System;
using Microsoft.Data.Sqlite;

namespace DeskGuard
{
    public static class SettingsDatabase
    {
        private const string ConnectionString = "Data Source=settings.db";

        public static void Initialize()
        {
            using (var connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Settings (
                        Id INTEGER PRIMARY KEY,
                        Pin TEXT,
                        Timeout INTEGER,
                        Attempts INTEGER,
                        Grace INTEGER
                    )";
                command.ExecuteNonQuery();
            }
        }

        public static void SaveSettings(string pin, int timeout, int attempts, int grace)
        {
            using (var connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @"
                    INSERT OR REPLACE INTO Settings (Id, Pin, Timeout, Attempts, Grace)
                    VALUES (1, @pin, @timeout, @attempts, @grace)";
                command.Parameters.AddWithValue("@pin", pin);
                command.Parameters.AddWithValue("@timeout", timeout);
                command.Parameters.AddWithValue("@attempts", attempts);
                command.Parameters.AddWithValue("@grace", grace);
                command.ExecuteNonQuery();
            }
        }

        public static (string Pin, int Timeout, int Attempts, int Grace)? LoadSettings()
        {
            using (var connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT Pin, Timeout, Attempts, Grace FROM Settings WHERE Id = 1";
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return (
                            reader.GetString(0),
                            reader.GetInt32(1),
                            reader.GetInt32(2),
                            reader.GetInt32(3)
                        );
                    }
                }
            }
            return null;
        }
    }
}
