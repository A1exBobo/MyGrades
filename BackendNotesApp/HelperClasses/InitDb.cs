using System.Data.SQLite;

public class InitializeDatabase
{
    private const string DbFile = "MyDatabase.sqlite";
    private const string ConnectionString =
        "Data Source=MyDatabase.sqlite;Version=3;Foreign Keys=True;";

    public InitializeDatabase()
    {
        // dacă baza de date există deja, nu o suprascriem
        if (File.Exists(DbFile)) return;

        var path = Path.Combine(AppContext.BaseDirectory, "HelperClasses", "Init.sql");
        var sql = File.ReadAllText(path);

        using var connection = new SQLiteConnection(ConnectionString);
        connection.Open();
        using var command = new SQLiteCommand(sql, connection);
        command.ExecuteNonQuery();
    }
}