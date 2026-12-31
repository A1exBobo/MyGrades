using System.Data.SQLite;
using Dapper;
using MyGrades.Entities;
using MyGrades.HelperClasses;

namespace MyGrades.Repositories;

public class NoteLaboratorRepo : IRepository<NoteLaborator>
{
    private static SQLiteConnection Open() =>
        new(DatabaseConfig.ConnectionString);

    public int Save(NoteLaborator notaLab)
    {
        using var c = Open();
        return c.ExecuteScalar<int>(
            "INSERT INTO NotaLaborator (LaboratorID, Nota) " +
            "VALUES (@LaboratorId, @Nota); " +
            "SELECT last_insert_rowid();", notaLab);
    }

    public void Update(NoteLaborator notaLab)
    {
        using var c = Open();
        c.Execute(
            "UPDATE NotaLaborator SET Nota = @Nota " +
            "WHERE ID = @Id", notaLab);
    }

    public void Delete(int id)
    {
        using var c = Open();
        c.Execute("DELETE FROM NotaLaborator WHERE ID = @id", new { id });
    }

    public NoteLaborator? Get(int id)
    {
        using var c = Open();
        return c.QuerySingleOrDefault<NoteLaborator>(
            "SELECT * FROM NotaLaborator WHERE ID = @id", new { id });
    }

    public List<NoteLaborator> GetByLaborator(int laboratorId)
    {
        using var c = Open();
        return c.Query<NoteLaborator>(
            "SELECT * FROM NotaLaborator WHERE LaboratorID = @laboratorId",
            new { laboratorId }).ToList();
    }
}