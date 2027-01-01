using EStore.ApiService.Presentation.ErrorHandlers;
using EStore.ApiService.Presentation.Security;
using EStore.Common.Security;

namespace EStore.ApiService.Presentation;

public static class PresentationServiceExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddErrorHandling()
        {
            return services.AddExceptionHandler<DomainExceptionHandler>()
                .AddExceptionHandler<GlobalExceptionHandler>()
                .AddProblemDetails(options => options.ConfigureProblemDetails());
        }

        public IServiceCollection AddRequestContext()
        {
            return services.AddHttpContextAccessor()
                .AddScoped<ICurrentUserContext, CurrentUserContext>()
                .AddScoped<IClientInfoContext, HttpClientInfoContext>();
        }
    }
}
