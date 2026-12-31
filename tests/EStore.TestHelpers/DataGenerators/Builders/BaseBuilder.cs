namespace EStore.TestHelpers.DataGenerators.Builders;

/// <summary>
/// A base builder class for constructing instances of <typeparamref name="TModel"/>.
/// </summary>
/// <typeparam name="TBuilder">The type of the builder.</typeparam>
/// <typeparam name="TModel">The type of the object being built.</typeparam>
public abstract class BaseBuilder<TBuilder, TModel>
    where TBuilder : BaseBuilder<TBuilder, TModel>, new()
    where TModel : class
{
    /// <summary>
    /// Implicitly converts the builder to an instance of <typeparamref name="TModel"/> 
    /// by calling the <see cref="Build"/> method.
    /// </summary>
    /// <param name="builder">The builder instance.</param>
    public static implicit operator TModel(BaseBuilder<TBuilder, TModel> builder) =>
        builder.Build();

    /// <summary>
    /// Creates a new instance of the builder.
    /// </summary>
    /// <returns>A new instance of <typeparamref name="TBuilder"/>.</returns>
    public static TBuilder Create() => new();

    /// <summary>
    /// Returns a valid instance of <typeparamref name="TModel"/> with default values.
    /// This method is useful for quickly obtaining a valid object without needing to configure the builder.
    /// </summary>
    /// <returns>A valid instance of <typeparamref name="TModel"/> with default values.</returns>
    public static TModel Default() => Create().Build();

    /// <summary>
    /// Builds and returns an instance of <typeparamref name="TModel"/> based on the current state of the builder.
    /// </summary>
    /// <returns>An instance of <typeparamref name="TModel"/> based on the current state of the builder.</returns>
    public abstract TModel Build();
}
