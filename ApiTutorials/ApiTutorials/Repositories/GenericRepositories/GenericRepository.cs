
using EducationManagementAPIs.Data;
using Microsoft.EntityFrameworkCore;

namespace EducationManagementAPIs.Repositories.GenericRepositories
{
    public class GenericRepository<T>(ApplicationDbContext context)
        : IGenericRepository<T> where T : class
    {
        protected readonly ApplicationDbContext _context = context;

        public async Task CreateEntityAsync(
            T entity,
            CancellationToken cancellationToken = default)
        {
            await _context.Set<T>().AddAsync(entity, cancellationToken);
        }

        public Task DeleteEntityAsync(
            T entity,
            CancellationToken cancellationToken = default)
        {
            _context.Set<T>().Remove(entity);
            return Task.CompletedTask;
        }

        public async Task<List<T>> GetAllEntitiesAsync(
            CancellationToken cancellationToken = default)
        {
            return await _context.Set<T>()
                .ToListAsync(cancellationToken);
        }

        public async Task<T?> GetEntityByIdAsync(
            int entityId,
            CancellationToken cancellationToken = default)
        {
            return await _context.Set<T>()
                .FindAsync(new object[] { entityId }, cancellationToken);
        }

        public async Task UpdateEntityAsync(
            int entityId,
            T entity,
            CancellationToken cancellationToken = default)
        {
            var existingEntity = await _context.Set<T>()
                .FindAsync(new object[] { entityId }, cancellationToken);

            if (existingEntity != null)
            {
                _context.Entry(existingEntity)
                    .CurrentValues.SetValues(entity);
            }
        }
    }
}
