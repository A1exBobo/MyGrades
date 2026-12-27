using System.Data.SQLite;
using BackendNotesApp.Entities;
using Dapper;

namespace BackendNotesApp.Repositories;

public class DistribuitaRepo : IRepository<Distribuita>
{
    private const string Cs =
        "Data Source=MyDatabase.sqlite;Version=3;Foreign Keys=True;";

    private static SQLiteConnection Open() => new(Cs);

    public int Save(Distribuita d)
    {
        using var c = Open();
        return c.ExecuteScalar<int>(
            "INSERT INTO Distribuita (CursID, NumarEvaluare, Nota) " +
            "VALUES (@CursId, @NumarEvaluare, @Nota); " +
            "SELECT last_insert_rowid();", d);
    }

    public void Update(Distribuita d)
    {
        using var c = Open();
        c.Execute(
            "UPDATE Distribuita SET NumarEvaluare = @NumarEvaluare, Nota = @Nota " +
            "WHERE ID = @Id", d);
    }

    public void Delete(int id)
    {
        using var c = Open();
        c.Execute("DELETE FROM Distribuita WHERE ID = @id", new { id });
    }

    public Distribuita? Get(int id)
    {
        using var c = Open();
        return c.QuerySingleOrDefault<Distribuita>(
            "SELECT * FROM Distribuita WHERE ID = @id", new { id });
    }

    public List<Distribuita> GetByCurs(int cursId)
    {
        using var c = Open();
        return c.Query<Distribuita>(
            "SELECT * FROM Distribuita WHERE CursID = @cursId",
            new { cursId }).ToList();
    }
}