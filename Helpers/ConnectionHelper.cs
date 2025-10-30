using System;

public static class ConnectionHelper
{
    public static string GetMySqlConnection()
    {
        return
            $"Server={Environment.GetEnvironmentVariable("DB_HOST")};" +
            $"Database={Environment.GetEnvironmentVariable("DB_NAME")};" +
            $"User={Environment.GetEnvironmentVariable("DB_USER")};" +
            $"Password={Environment.GetEnvironmentVariable("DB_PASS")};";
    }
}
