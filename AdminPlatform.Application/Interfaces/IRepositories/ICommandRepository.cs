using AdminPlatform.Identity.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdminPlatform.Identity.Application.Interfaces.IRepositories;

public interface ICommandRepository<TEntity>where TEntity : BaseEntity
{
    Task InsertAsync(TEntity entity);
    Task InsertAsync(IEnumerable<TEntity> entities);
    void Update(TEntity entity);
    void UpdateAsync(IEnumerable<TEntity> entities);
    void Delete(TEntity entity);
    void Delete(IEnumerable<TEntity> entities);

}

