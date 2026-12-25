namespace EStore.ApiService.Domain.Shared;

/// <summary>
/// Represents an entity with a unique identifier of type <typeparamref name="TId"/>.
/// </summary>
/// <typeparam name="TId">The type of the unique identifier.</typeparam>
public interface IEntity<out TId> : IEntity where TId : notnull
{
    TId Id { get; }
}

/// <summary>
/// Marker interface for entities.
/// </summary>
public interface IEntity;
