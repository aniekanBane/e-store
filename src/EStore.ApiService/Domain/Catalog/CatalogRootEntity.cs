using System.Runtime.CompilerServices;

using EStore.ApiService.Domain.Shared;
using EStore.ApiService.Domain.Shared.Exceptions;

namespace EStore.ApiService.Domain.Catalog;

/// <summary>
/// Represents the base class for aggregate roots in the catalog domain.
/// </summary>
/// <typeparam name="TId">The type of the aggregate root's identifier.</typeparam>
public abstract class CatalogRootEntity<TId> : AuditableEntity<TId>, IAggregateRoot
    where TId : notnull
{
    protected CatalogRootEntity(bool enabled, SeoMetadata seoMetadata) : this()
    {
        Enabled = enabled;
        SeoMetadata = ValidateSeoMetadata(seoMetadata, GetType().Name);
    }

    protected CatalogRootEntity() { } // ORM constructor

    /// <summary>
    /// Gets or sets the value indicating the functional state of the entity.
    /// </summary>
    /// <value>
    /// <c>true</c> if the entity is operational; otherwise, <c>false</c>.
    /// </value>
    public bool Enabled { get; private set; }

    /// <summary>
    /// Gets or sets the SEO metadata associated with the entity.
    /// </summary>
    public SeoMetadata SeoMetadata { get; private set; } = null!;

    public void Enable()
    {
        if (Enabled) return;

        Enabled = true;
        OnEnabled();
    }

    public void Disable()
    {
        if (!Enabled) return;

        Enabled = false;
        OnDisabled();
    }

    public void UpdateSeoMetadata(SeoMetadata seoMetadata)
    {
        seoMetadata = ValidateSeoMetadata(seoMetadata, GetType().Name);
        if (SeoMetadata.Equals(seoMetadata)) return;

        SeoMetadata = seoMetadata;
    }

    /// <summary>
    /// Called when the entity is enabled. 
    /// Override this method to implement custom behavior when the entity is enabled.
    /// </summary>
    protected virtual void OnEnabled() { }

    /// <summary>
    /// Called when the entity is disabled.
    /// Override this method to implement custom behavior when the entity is disabled.
    /// </summary>
    protected virtual void OnDisabled() { }

    /// <summary>
    /// Throws a <see cref="DomainException"/> if the aggregate root is disabled.
    /// </summary>
    /// <param name="entityName"></param>
    /// <param name="message"></param>
    /// <param name="operation"></param>
    /// <exception cref="DomainException"></exception>
    protected void ThrowIfDisabled(
        string entityName,
        string? message = null,
        [CallerMemberName] string? operation = null)
    {
        if (!Enabled)
        {
            message ??= $"Cannot perform the operation '{operation}' on a disabled {entityName}.";
            throw new DomainException($"{entityName}.Disabled", message);
        }
    }

    private static SeoMetadata ValidateSeoMetadata(SeoMetadata seoMetadata, string entityName)
    {
        DomainAssert.NotNull(
            seoMetadata,
            $"{entityName}.InvalidSeoMetadata",
            $"{entityName} seo metadata cannot be null."
        );

        return seoMetadata;
    }
}
