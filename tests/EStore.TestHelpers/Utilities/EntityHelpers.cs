using EStore.ApiService.Domain.Shared;

namespace EStore.TestHelpers.Utilities;

public static class EntityHelpers
{
    public static void SetId<TEntity, TId>(this TEntity entity, TId id)
        where TEntity : class, IEntity<TId>
        where TId : notnull
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(id);

        ReflectionHelpers.SetProperty(entity, nameof(IEntity<>.Id), id);
    }
}
