using System.ComponentModel.DataAnnotations;

using NodaTime;

namespace EStore.ApiService.Domain.Shared;

/// <summary>
/// <inheritdoc cref="IAuditableEntity"/>
/// </summary>
/// <typeparam name="TId">The type of the entity's unique identifier.</typeparam>
public abstract class AuditableEntity<TId> : BaseEntity<TId>, IAuditableEntity
    where TId : notnull
{
    [Timestamp]
    public uint Version { get; private set; } = default;

    public Instant LastModifiedAt { get; private set; } = default;

    public string LastModifiedBy { get; private set; } = string.Empty;

    public Instant CreatedAt { get; private set; } = default;

    public string CreatedBy { get; private set; } = string.Empty;
}
