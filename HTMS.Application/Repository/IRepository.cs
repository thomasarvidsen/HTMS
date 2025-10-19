namespace HTMS.Application.Repository;

public interface IRepository<TEntity> where TEntity : class
{
    Task<TEntity> GetRootNodeAsync();
    Task<IEnumerable<TEntity>> GetChildrenAsync(Guid id);
    Task CreateAsync(TEntity entity);
    Task DeleteAsync(Guid id);
    Task UpdateAsync(Guid id, TEntity newNode);
}