using AdminPlatform.Identity.Application.Interfaces.IRepositories;
using AdminPlatform.Identity.Domain.Common;
using AdminPlatform.Identity.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace AdminPlatform.Identity.Infrastructure.Repositories;

public class EfCommandRepository<TEntity>: ICommandRepository<TEntity> where TEntity : BaseEntity
{
    protected readonly AdminPlatformDbContext _context;
    protected readonly DbSet<TEntity> _entities;

    public EfCommandRepository(AdminPlatformDbContext context)
    {
        _context = context;
        _entities = _context.Set<TEntity>();
    }

    public async Task InsertAsync(TEntity entity)
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity));

        await _entities.AddAsync(entity);
    }
    public async Task  InsertAsync(IEnumerable<TEntity> entities)
    {
        if (entities == null)
            throw new ArgumentNullException(nameof(entities));

        await _entities.AddRangeAsync(entities);
    }

    public void  Update(TEntity entity)
    {
        _entities.Update(entity);
    }
    public void UpdateAsync(IEnumerable<TEntity> entities)
    {
        if (entities == null)
            throw new ArgumentNullException(nameof(entities));

         _entities.UpdateRange(entities);
    }
    public void Delete(TEntity entity)
    {
        _entities.Remove(entity);
    }
    public void Delete(IEnumerable<TEntity> entities)
    {
        if (entities == null)
            throw new ArgumentNullException(nameof(entities));

        _entities.RemoveRange(entities);
    }

    public  IQueryable<TEntity> Table => Entities;
    public virtual IQueryable<TEntity> TableNoTracking => Entities.AsNoTracking();
    protected virtual DbSet<TEntity> Entities
    {
        get
        {
            //_entities ??= _context.Set<TEntity>();

            return _entities;
        }
    }
}

