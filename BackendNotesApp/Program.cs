using System;
using BackendNotesApp.Repositories;

namespace BackendNotesApp;

public class Program
{
    public static void Main(string[] args)
    {
        new InitializeDatabase();

        var semestruRepo = new SemestruRepo();
        var materieRepo = new MaterieRepo();

        int semestruId = semestruRepo.Save(new Semestru { Numar = 1 });
        int materieId = materieRepo.Save(new Materie
        {
            Nume = "Franceza",
            NumarCredite = 3,
            PondereCurs = 50,
            SemestruId = semestruId
        });

        var m = materieRepo.Get(materieId);
        Console.WriteLine($"{m?.Id}: {m?.Nume}, {m?.NumarCredite} credite, semestrul {m?.SemestruId}");
    }
}