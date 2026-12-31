using System.Data.SQLite;
using Dapper;

namespace BackendNotesApp.Repositories;

public class CursRepo : IRepository<Curs>
{
    private const string Cs =
        "Data Source=MyDatabase.sqlite;Version=3;Foreign Keys=True;";

    private static SQLiteConnection Open() => new(Cs);

    public int Save(Curs curs)
    {
        using var c = Open();
        return c.ExecuteScalar<int>(
            "INSERT INTO Curs (MaterieID, AreDistribuita) " +
            "VALUES (@MaterieId, @AreDistribuita); " +
            "SELECT last_insert_rowid();", curs);
    }

    public void Update(Curs curs)
    {
        using var c = Open();
        c.Execute(
            "UPDATE Curs SET AreDistribuita = @AreDistribuita WHERE ID = @Id", curs);
    }

    public void Delete(int id)
    {
        using var c = Open();
        c.Execute("DELETE FROM Curs WHERE ID = @id", new { id });
    }

    public Curs? Get(int id)
    {
        using var c = Open();
        return c.QuerySingleOrDefault<Curs>(
            "SELECT * FROM Curs WHERE ID = @id", new { id });
    }

    public Curs? GetByMaterie(int materieId)
    {
        using var c = Open();
        return c.QuerySingleOrDefault<Curs>(
            "SELECT * FROM Curs WHERE MaterieID = @materieId", new { materieId });
    }
}