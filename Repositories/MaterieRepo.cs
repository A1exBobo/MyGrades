using System.Data.SQLite;
using Dapper;
using MyGrades.Entities;
using MyGrades.HelperClasses;

namespace MyGrades.Repositories;

public class MaterieRepo : IRepository<Materie>
{
    private static SQLiteConnection Open() =>
        new(DatabaseConfig.ConnectionString);

    public int SaveWithComponents(Materie materie, Curs curs, Laborator? laborator)
    {
        using var c = Open();
        c.Open();
        using var transaction = c.BeginTransaction();

        try
        {
            int materieId = c.ExecuteScalar<int>(
                "INSERT INTO Materie (Nume, NumarCredite, PondereCurs, SemestruID) " +
                "VALUES (@Nume, @NumarCredite, @PondereCurs, @SemestruId); " +
                "SELECT last_insert_rowid();",
                materie,
                transaction);

            curs.ID = materieId;
            curs.MaterieId = materieId;

            c.Execute(
                "INSERT INTO Curs (ID, MaterieID, AreDistribuita) " +
                "VALUES (@Id, @Id, @AreDistribuita);",
                new { Id = materieId, curs.AreDistribuita },
                transaction);

            if (laborator is not null)
            {
                laborator.Id = materieId;
                laborator.MaterieId = materieId;

                c.Execute(
                    "INSERT INTO Laborator (ID, MaterieID, NotaProiect, PondereProiect, NotaSeminar, PondereSeminar) " +
                    "VALUES (@Id, @Id, @NotaProiect, @PondereProiect, @NotaSeminar, @PondereSeminar);",
                    new
                    {
                        Id = materieId,
                        laborator.NotaProiect,
                        laborator.PondereProiect,
                        laborator.NotaSeminar,
                        laborator.PondereSeminar
                    },
                    transaction);
            }

            transaction.Commit();
            return materieId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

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

    public List<Materie> GetAll()
    {
        using var c = Open();
        return c.Query<Materie>("SELECT * FROM Materie ORDER BY Nume COLLATE NOCASE").ToList();
    }

    
}