namespace BackendNotesApp.Repositories;

public interface IRepository<T>
{
    int Save(T item);
    void Update(T item);
    void Delete(int id);
    T? Get(int id);
}