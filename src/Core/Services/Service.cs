using TodoList.src.Core.Interfaces;

namespace TodoList.src.Core.Services;

public class Service<T> : IService<T> where T : class
{
    protected readonly IRepository<T> _repository;

    public Service(IRepository<T> repository)
    {
        _repository = repository;
    }

    public virtual async Task<T> CreateAsync(T entity)
    {
        await _repository.CreateAsync(entity);
        return entity;
    }

    public virtual async Task DeleteAsync(int id)
    {
        await _repository.DeleteAsync(id);
    }

    public virtual async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public virtual async Task<T?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public virtual async Task UpdateAsync(int id, T entity)
    {
        await _repository.UpdateAsync(id, entity);
    }
}
