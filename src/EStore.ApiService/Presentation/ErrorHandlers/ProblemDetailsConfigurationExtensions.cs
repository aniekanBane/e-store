namespace EStore.ApiService.Presentation.ErrorHandlers;

public static class ProblemDetailsConfigurationExtensions
{
    /// <summary>
    /// Configures the <see cref="ProblemDetailsOptions"/> to customize the problem details response for API errors.
    /// </summary>
    /// <param name="options"></param>
    public static void ConfigureProblemDetails(this ProblemDetailsOptions options)
    {
        options.CustomizeProblemDetails = ctx =>
        {
            var hostEnvironment = ctx.HttpContext.RequestServices
                .GetRequiredService<IHostEnvironment>();

            string instance = $"{ctx.HttpContext.Request.Method} {ctx.HttpContext.Request.Path}";
            ctx.ProblemDetails.Instance = instance;
            ctx.ProblemDetails.Extensions["requestId"] = ctx.HttpContext.TraceIdentifier;

            if (ctx.Exception is { } ex && hostEnvironment.IsDevelopment())
            {
                ctx.ProblemDetails.Extensions["exception"] = new
                {
                    type = ex.GetType().FullName,
                    message = ex.Message,
                    source = ex.Source,
                    stackTrace = ex.StackTrace
                };
            }
        };
    }
}
