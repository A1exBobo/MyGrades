using MyGrades.Entities;
using MyGrades.Repositories;

namespace MyGrades.Services;

public class CatalogService            //o sa il folosesc in Program.cs
{
    private CursRepo cursRepo = new CursRepo();
    private LaboratorRepo laboratorRepo = new LaboratorRepo();
    private MaterieRepo materieRepo = new MaterieRepo();
    private DistribuitaRepo distribuitaRepo = new DistribuitaRepo();
    private NoteLaboratorRepo noteLaboratorRepo = new NoteLaboratorRepo();
    private SemestruRepo semestruRepo = new SemestruRepo();

   public float? CalculMedieCurs(int cursId)
    {
        List<Distribuita> distribuite = distribuitaRepo.GetByCurs(cursId);

        // fără note, sau cu o notă încă lipsă, nu există medie
        if (distribuite.Count == 0 || distribuite.Any(d => d.Nota is null))
            return null;

        return distribuite.Average(d => d.Nota);
    }

    public float? CalculMedieLaborator(int laboratorId)
    {
        var lab = laboratorRepo.Get(laboratorId);
        if (lab is null) return null;

        int pondereNote = 100 - lab.PondereProiect - lab.PondereSeminar;
        float suma = 0;

        if (pondereNote > 0)
        {
            var note = noteLaboratorRepo.GetByLaborator(laboratorId);
            if (note.Count == 0 || note.Any(n => n.Nota is null)) return null;
            suma += note.Average(n => n.Nota!.Value) * pondereNote;
        }

        if (lab.PondereProiect > 0)
        {
            if (lab.NotaProiect is null) return null;
            suma += lab.NotaProiect.Value * lab.PondereProiect;
        }

        if (lab.PondereSeminar > 0)
        {
            if (lab.NotaSeminar is null) return null;
            suma += lab.NotaSeminar.Value * lab.PondereSeminar;
        }

        return suma / 100;
    }

    public float? CalculMedieMaterie(int materieId)
    {
        var materie = materieRepo.Get(materieId);
        var curs = cursRepo.GetByMaterie(materieId);
        if (materie is null || curs is null) return null;

        float? medieCurs = CalculMedieCurs(curs.ID);

        var lab = laboratorRepo.GetByMaterie(materieId);
        if (lab is null) return medieCurs; // materie fără laborator

        float? medieLab = CalculMedieLaborator(lab.Id);
        if (medieCurs is null || medieLab is null) return null;

        return (medieCurs * materie.PondereCurs
                + medieLab * (100 - materie.PondereCurs)) / 100;
    }

    public float? CalculMedieSemestru(int semestruId)
    {
        var materii = materieRepo.GetBySemestru(semestruId);
        float suma = 0;
        int totalCredite = 0;

        foreach (var materie in materii)
        {
            float? medie = CalculMedieMaterie(materie.Id);
            if (medie is null) return null;                 // lipsesc note - vom afisa ca nu putem calcula media semestrului pana nu avem toate notele pentru toate materiile din semestru

            suma += medie.Value * materie.NumarCredite;
            totalCredite += materie.NumarCredite;
        }

        return totalCredite == 0 ? null : suma / totalCredite;
    }

     /*

     public void AdaugaNotaCurs()
    {
        ;
    }
    public void AdaugaNotaLaborator()
    {
        ;
    }
    
    public void Setproiect()
    {
        //laboratorul poate avea un proiect , care valoreaza un anumit procent din nota finala a laboratorului
        //pare o functie redundanta , pentru ca daca nu avem proiect , atunci ponderea lui este 0 , care poate fi facuta default 
        //la fel si cu nota seminarului , daca nu avem seminar , atunci ponderea lui este 0 , care poate fi facuta default
        ;
    }

    public void SetSeminar()
    {
        ;
    }

    public void Validate()
    {
        ;
    }

    */



}