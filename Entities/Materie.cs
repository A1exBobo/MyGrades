namespace MyGrades.Entities;

public class Materie
{
    public int Id { get; set; }
    public string Nume { get; set; } = "";
    public int NumarCredite { get; set; }
    public int PondereCurs { get; set; }
    public int SemestruId { get; set; }
}