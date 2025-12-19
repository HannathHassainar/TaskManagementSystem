using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Domain.Interfaces;
using TaskManagement.Repositories.Data;

namespace TaskManagement.Repositories.Implementation
{
    public class Repository<TEntity> : IRepository<TEntity> where TEntity : class
    {
        protected readonly TaskContext _context;

        public Repository(TaskContext context)
        {
            _context = context;
        }


        public async Task<TEntity> GetAsync(int id)
        {
            var list = await _context.Set<TEntity>().FindAsync(id);
            return list;
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync()
        {
            return await _context.Set<TEntity>().ToListAsync();
        }

        public IEnumerable<TEntity> FindAsync(Expression<Func<TEntity, bool>> predicate)
        {
            return _context.Set<TEntity>().Where(predicate);
        }

        public async Task<TEntity> AddAsync(TEntity entity)
        {

            var returnedResult = await _context.Set<TEntity>().AddAsync(entity);
            // await CommitAsync();
            return returnedResult.Entity;

        }
        public async Task<TEntity> AddAsync1(TEntity entity)
        {

            var entityEntry = await _context.Set<TEntity>().AddAsync(entity);
            await CommitAsync();
            if (entityEntry.State == EntityState.Added)
            {
                return entityEntry.Entity;
            }
            return null;

        }
        public TEntity Edit(TEntity entity)
        {
            var result = _context.Set<TEntity>().Update(entity);
            return result.Entity;
            // Commit();
        }
        public async Task AddRangeAsync(IEnumerable<TEntity> entities)
        {
            await _context.Set<TEntity>().AddRangeAsync(entities);
        }

        public TEntity Remove(TEntity entity)
        {
            var result = _context.Set<TEntity>().Remove(entity);
            return result.Entity;

            //Commit();
        }

        public void RemoveRange(IEnumerable<TEntity> entities)
        {
            _context.Set<TEntity>().RemoveRange(entities);
        }


        public async Task CommitAsync()
        {
            await _context.SaveChangesAsync();
        }

        async Task<IEnumerable<TEntity>> IRepository<TEntity>.FindAsync(Expression<Func<TEntity, bool>> predicate)
        {
            var test = await _context.Set<TEntity>().Where(predicate).ToListAsync<TEntity>();
            return test;
        }
        public void Commit()
        {
            _context.SaveChanges();
        }
    }
}
