namespace MyGrades.Entities;

public class Curs
{
    public int MaterieId { get; set; }
    private int _ID;
    private bool _AreDistribuita;


    public int ID { get => _ID; set => _ID = value; }
    public bool AreDistribuita { get => _AreDistribuita; set => _AreDistribuita = value; }
}