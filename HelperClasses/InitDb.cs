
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

        if (!File.Exists(DbFile))
        {
            var sqlPath = Path.Combine(AppContext.BaseDirectory, "Init.sql");

            if (!File.Exists(sqlPath))
                throw new FileNotFoundException(
                    "Fișierul Init.sql nu a fost găsit.",
                    sqlPath);

            using var connection = new SQLiteConnection(ConnectionString);
            connection.Open();

            using var command = new SQLiteCommand(File.ReadAllText(sqlPath), connection);
            command.ExecuteNonQuery();
        }

        EnsureSemestersExist();
    }

    private static void EnsureSemestersExist()
    {
        using var connection = new SQLiteConnection(ConnectionString);
        connection.Open();

        foreach (var semesterNumber in new[] { 1, 2 })
        {
            using var command = new SQLiteCommand(
                "INSERT INTO Semestru (Numar) " +
                "SELECT @Numar WHERE NOT EXISTS " +
                "(SELECT 1 FROM Semestru WHERE Numar = @Numar);",
                connection);
            command.Parameters.AddWithValue("@Numar", semesterNumber);
            command.ExecuteNonQuery();
        }
    }
}
