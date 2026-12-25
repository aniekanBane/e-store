using System.Runtime.CompilerServices;

namespace EStore.ApiService.Domain.Shared;

/// <summary>
/// <inheritdoc cref="IEntity{TId}"/>
/// </summary>
/// <remarks>
/// This class provides value-based equality comparison for entities based on their unique identifier. 
/// It implements <see cref="IEquatable{T}"/> to allow for efficient comparisons between instances of the same entity type.
/// </remarks>
/// <typeparam name="TId">The type of the entity's unique identifier.</typeparam>
#pragma warning disable S4035 // Subclasses cannot override Equals/GetHashCode (sealed).
public abstract class BaseEntity<TId> : IEntity<TId>, IEquatable<BaseEntity<TId>>
    where TId : notnull
{
#pragma warning restore S4035
    public TId Id { get; protected init; } = default!;

    public static bool operator ==(BaseEntity<TId>? left, BaseEntity<TId>? right) =>
        left?.Equals(right) ?? right is null;

    public static bool operator !=(BaseEntity<TId>? left, BaseEntity<TId>? right) =>
        !(left == right);

    /// <summary>
    /// Indicates whether the entity is transient 
    /// (i.e., it has not been persisted to the database or does not have a valid identifier).
    /// </summary>
    /// <returns><c>true</c> if the entity is transient; otherwise, <c>false</c>.</returns>
    public bool IsTransient() => EqualityComparer<TId>.Default.Equals(Id, default);

    public bool Equals(BaseEntity<TId>? other)
    {
        if (other is null) return false;

        if (ReferenceEquals(this, other)) return true;

        if (GetType() != other.GetType()) return false;

        if (IsTransient() || other.IsTransient()) return false;

        return EqualityComparer<TId>.Default.Equals(Id, other.Id);
    }

    public sealed override bool Equals(object? obj) => Equals(obj as BaseEntity<TId>);

    public sealed override int GetHashCode() =>
        IsTransient() ? RuntimeHelpers.GetHashCode(this) : HashCode.Combine(GetType(), Id);

    public sealed override string ToString() => $"{GetType().Name} [Id={Id}]";
}
