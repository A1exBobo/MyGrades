using System.Data.SQLite;
using Dapper;
using MyGrades.Entities;
using MyGrades.HelperClasses;

namespace MyGrades.Repositories;

public class CursRepo : IRepository<Curs>
{
    private static SQLiteConnection Open() =>
        new(DatabaseConfig.ConnectionString);

    public int Save(Curs curs)
    {
        using var c = Open();
        curs.ID = curs.MaterieId;
        c.Execute(
            "INSERT INTO Curs (ID, MaterieID, AreDistribuita) " +
            "VALUES (@MaterieId, @MaterieId, @AreDistribuita);", curs);
        return curs.MaterieId;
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