using EStore.Common.Security;
using EStore.ServiceDefaults;

namespace EStore.ApiService.Presentation.Security;

internal sealed class HttpClientInfoContext(IHttpContextAccessor httpContextAccessor) :
    IClientInfoContext
{
    public ClientInfoContext ClientInfo => field ??= ResolveClientInfo();

    private ClientInfoContext ResolveClientInfo()
    {
        var httpContext = httpContextAccessor.HttpContext;
        if (httpContext is null)
            return ClientInfoContext.Empty;

        var ipAddress = httpContext.GetClientIp();
        var userAgent = httpContext.Request.Headers.UserAgent.ToString();

        return new ClientInfoContext(IpAddress: ipAddress, UserAgent: userAgent);
    }
}
