using NodaTime;

namespace EStore.ApiService.Domain.Shared;

/// <summary>
/// Represents an <see cref="IEntity"/> that can be audited and tracked for changes.
/// </summary>
public interface IAuditableEntity : IEntity
{
    uint Version { get; }

    Instant LastModifiedAt { get; }

    string LastModifiedBy { get; }

    Instant CreatedAt { get; }

    string CreatedBy { get; }
}
