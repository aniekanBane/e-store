namespace EStore.ApiService.Domain.Shared;

/// <summary>
/// Marker interface for domain aggregate roots.
/// </summary>
/// <remarks>
/// This is an entity that serves as the entry point for a cluster of related entities 
/// and value objects, ensuring the integrity and consistency of the aggregate as a whole.
/// </remarks>
public interface IAggregateRoot;
