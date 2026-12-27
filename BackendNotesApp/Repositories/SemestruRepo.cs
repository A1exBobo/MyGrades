using System.Data.SQLite;
using Dapper;

namespace BackendNotesApp.Repositories;

public class SemestruRepo : IRepository<Semestru>
{
    private const string Cs =
        "Data Source=MyDatabase.sqlite;Version=3;Foreign Keys=True;";

    private static SQLiteConnection Open() => new(Cs);

    public int Save(Semestru s)
    {
        using var c = Open();
        return c.ExecuteScalar<int>(
            "INSERT INTO Semestru (Numar) VALUES (@Numar); SELECT last_insert_rowid();", s);
    }

    public void Update(Semestru s)
    {
        using var c = Open();
        c.Execute("UPDATE Semestru SET Numar = @Numar WHERE ID = @Id", s);
    }

    public void Delete(int id)
    {
        using var c = Open();
        c.Execute("DELETE FROM Semestru WHERE ID = @id", new { id });
    }

    public Semestru? Get(int id)
    {
        using var c = Open();
        return c.QuerySingleOrDefault<Semestru>(
            "SELECT * FROM Semestru WHERE ID = @id", new { id });
    }
}