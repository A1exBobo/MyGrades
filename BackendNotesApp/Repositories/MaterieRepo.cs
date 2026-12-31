using System.Data.SQLite;
using Dapper;

namespace BackendNotesApp.Repositories;

public class MaterieRepo : IRepository<Materie>
{
    private const string Cs =
        "Data Source=MyDatabase.sqlite;Version=3;Foreign Keys=True;";

    private static SQLiteConnection Open() => new(Cs);

    public int Save(Materie m)
    {
        using var c = Open();
        return c.ExecuteScalar<int>(
            "INSERT INTO Materie (Nume, NumarCredite, PondereCurs, SemestruID) " +
            "VALUES (@Nume, @NumarCredite, @PondereCurs, @SemestruId); " +
            "SELECT last_insert_rowid();", m);
    }

    public void Update(Materie m)
    {
        using var c = Open();
        c.Execute(
            "UPDATE Materie SET Nume = @Nume, NumarCredite = @NumarCredite, " +
            "PondereCurs = @PondereCurs, SemestruID = @SemestruId WHERE ID = @Id", m);
    }

    public void Delete(int id)
    {
        using var c = Open();
        c.Execute("DELETE FROM Materie WHERE ID = @id", new { id });
    }

    public Materie? Get(int id)
    {
        using var c = Open();
        return c.QuerySingleOrDefault<Materie>(
            "SELECT * FROM Materie WHERE ID = @id", new { id });
    }

    public List<Materie> GetBySemestru(int semestruId)
    {
        using var c = Open();
        return c.Query<Materie>(
            "SELECT * FROM Materie WHERE SemestruID = @semestruId",
            new { semestruId }).ToList();
    }

    
}