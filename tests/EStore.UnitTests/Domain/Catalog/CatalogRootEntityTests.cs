using EStore.ApiService.Domain.Catalog;
using EStore.ApiService.Domain.Shared.Exceptions;
using EStore.TestHelpers.DataGenerators.Builders.Catalog;

namespace EStore.UnitTests.Domain.Catalog;

public sealed class CatalogRootEntityTests
{
    private sealed class TestCatalogRootEntity : CatalogRootEntity<Guid>
    {
        public TestCatalogRootEntity()
            : base(true, SeoMetadataBuilder.Default()) { }

        public TestCatalogRootEntity(bool enabled, SeoMetadata seoMetadata)
            : base(enabled, seoMetadata) { }

        public int OnEnabledCallCount { get; private set; }

        public int OnDisabledCallCount { get; private set; }

        public void ExecuteGuardedOperation(string? message = null) =>
            ThrowIfDisabled(nameof(TestCatalogRootEntity), message);

        protected override void OnEnabled() => OnEnabledCallCount++;

        protected override void OnDisabled() => OnDisabledCallCount++;
    }

    [Fact]
    public void Constructor_SetsEnabledAndSeoMetadata()
    {
        // Arrange
        var seoMetadata = SeoMetadataBuilder.Create().UseSeed(1).Build();

        // Act
        var entity = new TestCatalogRootEntity(enabled: false, seoMetadata);

        // Assert
        Assert.False(entity.Enabled);
        Assert.Equal(seoMetadata, entity.SeoMetadata);
    }

    [Fact]
    public void Constructor_ThrowsWhenSeoMetadataIsNull()
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            new TestCatalogRootEntity(enabled: true, null!));

        Assert.Equal($"{nameof(TestCatalogRootEntity)}.InvalidSeoMetadata", exception.ErrorCode);
    }

    [Fact]
    public void Enable_SetsEnabledTrueAndInvokesHook()
    {
        // Arrange
        var entity = new TestCatalogRootEntity(enabled: false, SeoMetadataBuilder.Default());

        // Act
        entity.Enable();

        // Assert
        Assert.True(entity.Enabled);
        Assert.Equal(1, entity.OnEnabledCallCount);
    }

    [Fact]
    public void Enable_IsIdempotentWhenAlreadyEnabled()
    {
        // Arrange
        var entity = new TestCatalogRootEntity(enabled: true, SeoMetadataBuilder.Default());

        // Act
        entity.Enable();

        // Assert
        Assert.True(entity.Enabled);
        Assert.Equal(0, entity.OnEnabledCallCount);
    }

    [Fact]
    public void Disable_SetsEnabledFalseAndInvokesHook()
    {
        // Arrange
        var entity = new TestCatalogRootEntity(enabled: true, SeoMetadataBuilder.Default());

        // Act
        entity.Disable();

        // Assert
        Assert.False(entity.Enabled);
        Assert.Equal(1, entity.OnDisabledCallCount);
    }

    [Fact]
    public void Disable_IsIdempotentWhenAlreadyDisabled()
    {
        // Arrange
        var entity = new TestCatalogRootEntity(enabled: false, SeoMetadataBuilder.Default());

        // Act
        entity.Disable();

        // Assert
        Assert.False(entity.Enabled);
        Assert.Equal(0, entity.OnDisabledCallCount);
    }

    [Fact]
    public void UpdateSeoMetadata_UpdatesMetadata()
    {
        // Arrange
        var entity = new TestCatalogRootEntity();
        var updated = SeoMetadataBuilder.Create().UseSeed(2).Build();

        // Act
        entity.UpdateSeoMetadata(updated);

        // Assert
        Assert.Equal(updated, entity.SeoMetadata);
    }

    [Fact]
    public void UpdateSeoMetadata_ThrowsWhenNull()
    {
        // Arrange
        var entity = new TestCatalogRootEntity();

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => entity.UpdateSeoMetadata(null!));

        Assert.Equal($"{nameof(TestCatalogRootEntity)}.InvalidSeoMetadata", exception.ErrorCode);
    }

    [Fact]
    public void ThrowIfDisabled_DoesNotThrowWhenEnabled()
    {
        // Arrange
        var entity = new TestCatalogRootEntity(enabled: true, SeoMetadataBuilder.Default());

        // Act & Assert
        entity.ExecuteGuardedOperation();
    }

    [Fact]
    public void ThrowIfDisabled_ThrowsWithDefaultMessageWhenDisabled()
    {
        // Arrange
        var entity = new TestCatalogRootEntity(enabled: false, SeoMetadataBuilder.Default());

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => entity.ExecuteGuardedOperation());

        Assert.Equal($"{nameof(TestCatalogRootEntity)}.Disabled", exception.ErrorCode);
        Assert.Contains(nameof(TestCatalogRootEntity.ExecuteGuardedOperation), exception.Message);
    }

    [Fact]
    public void ThrowIfDisabled_ThrowsWithCustomMessageWhenProvided()
    {
        // Arrange
        var entity = new TestCatalogRootEntity(enabled: false, SeoMetadataBuilder.Default());
        const string customMessage = "Entity cannot be modified while disabled.";

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            entity.ExecuteGuardedOperation(customMessage));

        Assert.Equal($"{nameof(TestCatalogRootEntity)}.Disabled", exception.ErrorCode);
        Assert.Equal(customMessage, exception.Message);
    }
}
