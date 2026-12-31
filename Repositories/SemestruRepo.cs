using System.Data.SQLite;
using Dapper;
using MyGrades.Entities;
using MyGrades.HelperClasses;

namespace MyGrades.Repositories;

public class SemestruRepo : IRepository<Semestru>
{
    private static SQLiteConnection Open() =>
        new(DatabaseConfig.ConnectionString);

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

    public List<Semestru> GetAll()
    {
        using var c = Open();
        return c.Query<Semestru>("SELECT * FROM Semestru ORDER BY Numar").ToList();
    }
}