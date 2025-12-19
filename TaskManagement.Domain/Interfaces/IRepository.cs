using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagement.Domain.Interfaces
{
    public interface IRepository<TEntity> where TEntity : class
    {
        Task<TEntity> GetAsync(int id);
        Task<IEnumerable<TEntity>> GetAllAsync();
        Task<IEnumerable<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate);
        Task<TEntity> AddAsync(TEntity entity);
        TEntity Edit(TEntity entity);
        Task AddRangeAsync(IEnumerable<TEntity> entities);
        TEntity Remove(TEntity entity);
        void RemoveRange(IEnumerable<TEntity> entities);

        Task CommitAsync();
        void Commit();
    }
}
