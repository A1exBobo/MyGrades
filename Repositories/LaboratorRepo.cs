using System.Data.SQLite;
using Dapper;
using MyGrades.Entities;
using MyGrades.HelperClasses;

namespace MyGrades.Repositories;

public class LaboratorRepo : IRepository<Laborator>
{
    private static SQLiteConnection Open() =>
        new(DatabaseConfig.ConnectionString);

    public int Save(Laborator laborator)
    {
        using var c = Open();
        c.Execute(
            "INSERT INTO Laborator (ID, MaterieID, NotaProiect, PondereProiect, NotaSeminar, PondereSeminar) " +
            "VALUES (@MaterieId, @MaterieId, @NotaProiect, @PondereProiect, @NotaSeminar, @PondereSeminar);",
            laborator);
        return laborator.MaterieId;
    }

    public void Update(Laborator laborator)
    {
        using var c = Open();
        c.Execute(
            "UPDATE Laborator SET MaterieID = @MaterieID,NotaProiect = @NotaProiect,PondereProiect = @PondereProiect,NotaSeminar = @NotaSeminar,PondereSeminar = @PondereSeminar WHERE ID = @Id", laborator);
    }

    public void Delete(int id)
    {
        using var c = Open();
        c.Execute("DELETE FROM Laborator WHERE ID = @id", new { id });
    }

    public Laborator? Get(int id)
    {
        using var c = Open();
        return c.QuerySingleOrDefault<Laborator>(
            "SELECT * FROM Laborator WHERE ID = @id", new { id });
    }
    
    public Laborator? GetByMaterie(int materieId)
    {
        using var c = Open();
        return c.QuerySingleOrDefault<Laborator>(
            "SELECT * FROM Laborator WHERE MaterieID = @materieId", new { materieId });
    }

}