using System.Data.SQLite;
using Dapper;

namespace BackendNotesApp.Repositories;

public class LaboratorRepo : IRepository<Laborator>
{
    private const string Cs =
        "Data Source=MyDatabase.sqlite;Version=3;Foreign Keys=True;";

    private static SQLiteConnection Open() => new(Cs);

    public int Save(Laborator laborator)
    {
        using var c = Open();
        return c.ExecuteScalar<int>(
            "INSERT INTO Laborator (MaterieID,NotaProiect,PondereProiect,NotaSeminar,PondereSeminar) " +
            "VALUES (@MaterieID,@NotaProiect,@PondereProiect,@NotaSeminar,@PondereSeminar); " +
            "SELECT last_insert_rowid();", laborator);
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