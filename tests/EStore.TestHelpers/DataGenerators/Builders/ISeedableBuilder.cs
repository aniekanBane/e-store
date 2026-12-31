namespace EStore.TestHelpers.DataGenerators.Builders;

/// <summary>
/// Defines a contract for builders that can be seeded with a specific value to produce deterministic results.
/// </summary>
/// <typeparam name="TBuilder">The type of the builder.</typeparam>
public interface ISeedableBuilder<out TBuilder>
{
    /// <summary>
    /// Sets the seed value for the builder, allowing for deterministic generation of data.
    /// </summary>
    /// <param name="seed">The seed value to use for the builder.</param>
    /// <returns>The same <typeparamref name="TBuilder"/> instance with the seed applied.</returns>
    TBuilder UseSeed(int seed);
}
