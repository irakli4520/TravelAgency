namespace TravelAgency.Repositories.Interfaces;

public interface IBaseRepository<T> : IDisposable
{
    public T? GetById(params object[] id);
    public IEnumerable<T> GetAll();
    public void Add(T entity);
    public void AddRange(IEnumerable<T> entities);
    public void Update(T entity);
    public void Delete(params object[] id);

}