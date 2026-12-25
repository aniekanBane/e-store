namespace EStore.ApiService.Domain.Shared.Exceptions;

/// <summary>
/// Represents a domain-related error that occurs within the application.
/// </summary>
public class DomainException : Exception
{
    public string ErrorCode { get; }

    public DomainException(string errorCode, string message) : base(message)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(errorCode);
        ErrorCode = errorCode;
    }

    public DomainException(string errorCode, string message, Exception innerException) :
        base(message, innerException)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(errorCode);
        ErrorCode = errorCode;
    }
}
