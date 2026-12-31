namespace MyGrades.Entities;

public class Laborator
{
    public int Id { get; set; }
    public int MaterieId { get; set; }
    public float? NotaProiect { get; set; }
    public int PondereProiect { get; set; }
    public float? NotaSeminar { get; set; }
    public int PondereSeminar { get; set; }
}