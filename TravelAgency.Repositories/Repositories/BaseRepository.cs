using Microsoft.EntityFrameworkCore;
using TravelAgency.Entities.Interfaces;
using TravelAgency.Repositories.Interfaces;

namespace TravelAgency.Repositories.Repositories;

internal class BaseRepository<T> : IBaseRepository<T> where T : class
{
    private readonly DbSet<T> _dbSet;
    private bool _disposed = false;

    protected BaseRepository(TravelAgencyDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _dbSet = context.Set<T>();
    }
    
    protected DbSet<T> DbSet => _disposed
        ? throw new ObjectDisposedException(GetType().Name)
        : _dbSet;

    public virtual T? GetById(params object[] id)
    {
        return DbSet.Find(id) ?? throw new KeyNotFoundException($"{nameof(T)} with {string.Join(", ", id)} id not found");
    }

    public virtual IEnumerable<T> GetAll()
    {
        return DbSet.AsNoTracking().ToList();
    }

    public virtual void Add(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        DbSet.Add(entity);
    }

    public virtual void AddRange(IEnumerable<T> entities)
    {
        DbSet.AddRange(entities);
    }

    public virtual void Update(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        if (entity is IUpdatable item)
            item.UpdateDate = DateTime.Now;
        DbSet.Update(entity);
    }

    public virtual void Delete(params object [] id)
    {
        ArgumentNullException.ThrowIfNull(id);
        var entity = GetById(id);
        if (entity is ISoftDeletable item)
        {
            item.IsActive = false;
            item.UpdateDate = DateTime.Now;
        }
        else
        {
            DbSet.Remove(entity!);
        }
    }
    
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    private void Dispose(bool disposing)
    {
        if (_disposed)
            return;
        _disposed = true;
    }
    
    ~BaseRepository()
    {
        Dispose(false);
    }
}