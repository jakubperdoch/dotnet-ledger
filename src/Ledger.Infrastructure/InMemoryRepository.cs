using Ledger.Domain;

namespace Ledger.Infrastructure;

public sealed class InMemoryRepository<T> : IRepository<T> where T : IEntity
{
    private readonly Dictionary<Guid, T> _items = [];

    public T? GetById(Guid id)
    {
        return _items.GetValueOrDefault(id);
    }

    public void Add(T item)
    {
        if (!_items.TryAdd(item.Id, item))
        {
            throw new InvalidOperationException($"Entity with id: {item.Id} already exists.");
        }
    }

    public async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return _items.GetValueOrDefault(id);
    }

    public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (!_items.TryAdd(entity.Id, entity))
        {
            throw new InvalidOperationException($"Entity {entity.Id} already exists.");
        }
    }

    public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return _items.Values.ToList();
    }
}
