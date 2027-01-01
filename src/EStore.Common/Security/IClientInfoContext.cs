namespace EStore.Common.Security;

public interface IClientInfoContext
{
    ClientInfoContext ClientInfo { get; }
}

public sealed record ClientInfoContext(string? IpAddress, string? UserAgent)
{
    public static ClientInfoContext Empty { get; } = new(null, null);
}
