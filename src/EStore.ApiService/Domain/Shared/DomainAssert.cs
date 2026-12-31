using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;

using EStore.ApiService.Domain.Shared.Exceptions;

namespace EStore.ApiService.Domain.Shared;

/// <summary>
/// Provides assertion methods for validating domain objects.
/// </summary>
public static class DomainAssert
{
    public static void True(
        [DoesNotReturnIf(false)] bool condition,
        string errorCode,
        string message)
    {
        if (!condition)
            throw new DomainException(errorCode, message);
    }

    public static void NotNull<T>(
        [NotNull] T? value,
        string errorCode,
        string? message = null,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        if (value is null)
        {
            message ??= $"{paramName} cannot be null.";
            throw new DomainException(errorCode, message);
        }
    }

    public static void NotBlank(
        [NotNull] string? value,
        string errorCode,
        string? message = null,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            message ??= $"{paramName} cannot be empty.";
            throw new DomainException(errorCode, message);
        }
    }

    public static void ExactLength(
        string value,
        int expectedLength,
        string errorCode,
        string? message = null,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        if (value.Length != expectedLength)
        {
            message ??= $"{paramName} must be exactly {expectedLength} characters; was: {value.Length}.";
            throw new DomainException(errorCode, message);
        }
    }

    public static void MaxLength(
        string value,
        int maxLength,
        string errorCode,
        string? message = null,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        if (value.Length > maxLength)
        {
            message ??= $"{paramName} cannot exceed {maxLength} characters; was: {value.Length}.";
            throw new DomainException(errorCode, message);
        }
    }

    public static void Range<E>(
        E value,
        string errorCode,
        string? message = null,
        [CallerArgumentExpression(nameof(value))] string? paramName = null) where E : struct, Enum
    {
        if (!Enum.IsDefined(value))
        {
            message ??= $"{paramName} has an invalid value: {value} is not a valid {typeof(E).Name} value.";
            throw new DomainException(errorCode, message);
        }
    }

    public static void Range<T>(
        T value,
        T from,
        T to,
        string errorCode,
        string? message = null,
        [CallerArgumentExpression(nameof(value))] string? paramName = null) where T : IComparable<T>
    {
        if (value.CompareTo(from) < 0 || value.CompareTo(to) > 0)
        {
            message ??= $"{paramName} must be between {from} and {to}; was: {value}.";
            throw new DomainException(errorCode, message);
        }
    }

    public static void NonNegative<T>(
        T value,
        string errorCode,
        string? message = null,
        [CallerArgumentExpression(nameof(value))] string? paramName = null) where T : INumber<T>
    {
        if (value < T.Zero)
        {
            message ??= $"{paramName} cannot be negative; was: {value}.";
            throw new DomainException(errorCode, message);
        }
    }

    public static void Positive<T>(
        T value,
        string errorCode,
        string? message = null,
        [CallerArgumentExpression(nameof(value))] string? paramName = null) where T : INumber<T>
    {
        if (value <= T.Zero)
        {
            message ??= $"{paramName} must be positive; was: {value}.";
            throw new DomainException(errorCode, message);
        }
    }
}
