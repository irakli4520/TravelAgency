using Microsoft.EntityFrameworkCore;
using TravelAgency.Repositories.Interfaces;

namespace TravelAgency.Repositories.Repositories;

internal class BaseRepository<T> : IBaseRepository<T> where T : class
{
    protected readonly TravelAgencyDbContext Context;
    protected readonly DbSet<T> DbSet;

    public BaseRepository(TravelAgencyDbContext context)
    {
        Context = context ?? throw new ArgumentNullException(nameof(context));
        DbSet = context.Set<T>();
    }

    public virtual T? GetById(params object[] id)
    {
        return DbSet.Find(id) ?? throw new KeyNotFoundException($"{nameof(T)} with {id} id not found");
    }

    public virtual IEnumerable<T> GetAll()
    {
        return DbSet.ToList();
    }

    public virtual void Add(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        DbSet.Add(entity);
        Context.SaveChanges();
    }

    public virtual void AddRange(IEnumerable<T> entities)
    {
        DbSet.AddRange(entities);
        Context.SaveChanges();
    }

    public virtual void Update(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        
        DbSet.Update(entity);
        Context.SaveChanges();
    }

    public virtual void Delete(params object[] id)
    {
        DbSet.Remove(GetById(id)!);
    }
}