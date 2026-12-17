
namespace EducationManagementAPIs.Repositories.GenericRepositories
{
    public interface IGenericRepository<T> where T : class
    {
        Task<T?> GetEntityByIdAsync(
            int entityId,
            CancellationToken cancellationToken = default);

        Task<List<T>> GetAllEntitiesAsync(
            CancellationToken cancellationToken = default);

        Task CreateEntityAsync(
            T entity,
            CancellationToken cancellationToken = default);

        Task UpdateEntityAsync(
            int entityId,
            T entity,
            CancellationToken cancellationToken = default);

        Task DeleteEntityAsync(
            T entity,
            CancellationToken cancellationToken = default);
    }
}
