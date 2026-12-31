
using System.Data.SQLite;

namespace MyGrades.HelperClasses;

public class InitializeDatabase
{
    private static readonly string DataDirectory =
        Path.Combine(AppContext.BaseDirectory, "Data");

    private static readonly string DbFile =
        Path.Combine(DataDirectory, "MyDatabase.sqlite");

    private static readonly string ConnectionString =
        $"Data Source={DbFile};Version=3;Foreign Keys=True;";

    public InitializeDatabase()
    {
        Directory.CreateDirectory(DataDirectory);

        if (File.Exists(DbFile))
            return;

        var sqlPath = Path.Combine(
            AppContext.BaseDirectory,
            "Init.sql");

        if (!File.Exists(sqlPath))
            throw new FileNotFoundException(
                "Fișierul Init.sql nu a fost găsit.",
                sqlPath);

        var sql = File.ReadAllText(sqlPath);

        using var connection = new SQLiteConnection(ConnectionString);
        connection.Open();

        using var command = new SQLiteCommand(sql, connection);
        command.ExecuteNonQuery();
    }
}
