using System.Data.SQLite;
using BackendNotesApp.Entities;
using Dapper;

namespace BackendNotesApp.Repositories;
public class NoteLaborator
{
    public int Id { get; set; }
    public int LaboratorId { get; set; }
    public float? Nota { get; set; }
}