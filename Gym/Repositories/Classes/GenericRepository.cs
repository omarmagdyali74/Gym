using Gym.Entity;
using Gym.Repositories.Interfaces;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym.Repositories.Classes
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : class
    {
        private readonly GymContext _gymContext;
        public GenericRepository(GymContext gymContext) 
        { 
            _gymContext = gymContext;
        }
        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await _gymContext.SaveChangesAsync();
            }
            catch (DbUpdateException e)
            {
                Console.WriteLine(e);
                return 0;
            }
        }
        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
            return await _gymContext.Set<TEntity>().AsNoTracking().ToListAsync(ct);
        }

        public async Task<TEntity> GetBYIDAsync(int id, CancellationToken ct = default)
        {
            return await _gymContext.Set<TEntity>().FindAsync(id, ct);
        }
        public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            _gymContext.Set<TEntity>().Add(entity);
            return await SaveAsync(ct);
        }


        public async Task<int> DeleteASync(TEntity entity, CancellationToken ct = default)
        {
            _gymContext.Set<TEntity>().Remove(entity);
            return await SaveAsync(ct);
        }


        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }
        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        {
            return await _gymContext.Set<TEntity>().AnyAsync(predicate, ct);
        }

        public async Task<int> CountAsync(Expression<Func<TEntity, bool>>? predicate, CancellationToken ct = default)
        {
            return predicate is null ? await _gymContext.Set<TEntity>().CountAsync(ct) : await _gymContext.Set<TEntity>().CountAsync(predicate, ct);
        }
    }
}
