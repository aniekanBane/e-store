using EStore.ApiService.Domain.Shared;

namespace EStore.UnitTests.Domain.Shared;

public sealed class BaseEntityTests
{
    private sealed class TestEntity : BaseEntity<Guid>
    {
        public TestEntity(Guid id)
        {
            Id = id;
        }
    }

    private sealed class OtherTestEntity : BaseEntity<Guid>
    {
        public OtherTestEntity(Guid id)
        {
            Id = id;
        }
    }

    private sealed class StringIdEntity : BaseEntity<string>
    {
        public StringIdEntity() { }
    }

    [Fact]
    public void IsTransient_ReturnsTrueWhenIdIsDefault()
    {
        var entity = new TestEntity(Guid.Empty);

        Assert.True(entity.IsTransient());
    }

    [Fact]
    public void IsTransient_ReturnsFalseWhenIdIsNotDefault()
    {
        var entity = new TestEntity(Guid.NewGuid());

        Assert.False(entity.IsTransient());
    }

    [Fact]
    public void IsTransient_ReturnsTrueWhenReferenceTypeIdIsUnset()
    {
        var entity = new StringIdEntity();

        Assert.True(entity.IsTransient());
    }

    [Fact]
    public void Equals_ReturnsTrueForSameReference()
    {
        var persisted = new TestEntity(Guid.NewGuid());
        var transient = new TestEntity(Guid.Empty);

        Assert.True(persisted.Equals(persisted));
        Assert.True(persisted.Equals((object)persisted));
        Assert.True(transient.Equals(transient));
        Assert.True(transient.Equals((object)transient));
    }

    [Fact]
    public void Equals_ReturnsFalseForNullOrDifferentObjectType()
    {
        var entity = new TestEntity(Guid.NewGuid());

        Assert.False(entity.Equals((BaseEntity<Guid>?)null));
        Assert.False(entity.Equals((object?)null));
        Assert.False(entity.Equals("not an entity"));
    }

    [Fact]
    public void Equals_ReturnsTrueForSameTypeAndSameNonDefaultId()
    {
        var id = Guid.NewGuid();
        var first = new TestEntity(id);
        var second = new TestEntity(id);

        Assert.True(first.Equals(second));
        Assert.True(first.Equals((object)second));
    }

    [Fact]
    public void Equals_ReturnsFalseForSameTypeAndDifferentIds()
    {
        var first = new TestEntity(Guid.NewGuid());
        var second = new TestEntity(Guid.NewGuid());

        Assert.False(first.Equals(second));
        Assert.False(first.Equals((object)second));
    }

    [Fact]
    public void Equals_ReturnsFalseForDifferentEntityTypesWithSameId()
    {
        var id = Guid.NewGuid();
        var first = new TestEntity(id);
        var second = new OtherTestEntity(id);

        Assert.False(first.Equals(second));
        Assert.False(first.Equals((object)second));
    }

    [Fact]
    public void Equals_ReturnsFalseForDistinctTransientEntities()
    {
        var first = new TestEntity(Guid.Empty);
        var second = new TestEntity(Guid.Empty);

        Assert.False(first.Equals(second));
        Assert.False(first.Equals((object)second));
    }

    [Fact]
    public void Equals_ReturnsFalseWhenOnlyOneEntityIsTransient()
    {
        var transient = new TestEntity(Guid.Empty);
        var persisted = new TestEntity(Guid.NewGuid());

        Assert.False(transient.Equals(persisted));
        Assert.False(persisted.Equals(transient));
    }

    [Fact]
    public void EqualityOperators_HandleNullOperands()
    {
        TestEntity? nullEntity = null;
        var entity = new TestEntity(Guid.NewGuid());

        Assert.Null(nullEntity);
        Assert.Null(nullEntity);
        Assert.False(nullEntity == entity);
        Assert.True(nullEntity != entity);
        Assert.False(entity == nullEntity);
        Assert.True(entity != nullEntity);
    }

    [Fact]
    public void EqualityOperators_CompareEntitiesByTypeAndId()
    {
        var id = Guid.NewGuid();
        var first = new TestEntity(id);
        var same = new TestEntity(id);
        var differentId = new TestEntity(Guid.NewGuid());
        var differentType = new OtherTestEntity(id);
        var transientA = new TestEntity(Guid.Empty);
        var transientB = new TestEntity(Guid.Empty);

        Assert.True(first == same);
        Assert.False(first != same);

        Assert.False(first == differentId);
        Assert.True(first != differentId);

        Assert.False(first == differentType);
        Assert.True(first != differentType);

        Assert.False(transientA == transientB);
        Assert.True(transientA != transientB);
    }

    [Fact]
    public void GetHashCode_MatchesForSameTypeAndSameNonDefaultId()
    {
        var id = Guid.NewGuid();
        var first = new TestEntity(id);
        var second = new TestEntity(id);

        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void GetHashCode_IncludesEntityType()
    {
        var id = Guid.NewGuid();
        var first = new TestEntity(id);
        var second = new OtherTestEntity(id);

        Assert.NotEqual(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void GetHashCode_DoesNotThrowForTransientReferenceTypeId()
    {
        var entity = new StringIdEntity();

        var firstHash = entity.GetHashCode();
        var secondHash = entity.GetHashCode();

        Assert.Equal(firstHash, secondHash);
    }

    [Fact]
    public void GetHashCode_IsStableForTransientEntity()
    {
        var first = new TestEntity(Guid.Empty);
        var second = new TestEntity(Guid.Empty);

        Assert.Equal(first.GetHashCode(), first.GetHashCode());

        var set = new HashSet<BaseEntity<Guid>> { first, second };
        Assert.Equal(2, set.Count);
        Assert.Contains(first, set);
        Assert.Contains(second, set);
    }

    [Fact]
    public void ToString_FormatsTypeNameAndId()
    {
        var id = Guid.NewGuid();
        var entity = new TestEntity(id);

        Assert.Equal($"TestEntity [Id={id}]", entity.ToString());
    }
}
