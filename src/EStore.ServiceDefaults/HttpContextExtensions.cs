using System.Net;

using Microsoft.AspNetCore.Http;

namespace EStore.ServiceDefaults;

/// <summary>
/// Provides extension methods for the <see cref="HttpContext"/>.
/// </summary>
public static class HttpContextExtensions
{
    /// <summary>
    /// Gets the client IP address from the <see cref="HttpContext"/>.
    /// </summary>
    /// <param name="httpContext">The <see cref="HttpContext"/> instance.</param>
    /// <returns>The client IP address, or <c>null</c> if it cannot be determined.</returns>
    public static string? GetClientIp(this HttpContext? httpContext)
    {
        IPAddress? ipAddress = httpContext?.Connection.RemoteIpAddress;
        if (ipAddress is null)
            return null;

        return ipAddress.IsIPv4MappedToIPv6
            ? ipAddress.MapToIPv4().ToString()
            : ipAddress.ToString();
    }
}
