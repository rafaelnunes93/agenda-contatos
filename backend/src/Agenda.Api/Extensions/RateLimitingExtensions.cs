using System.Threading.RateLimiting;

namespace Agenda.Api.Extensions;

internal static class RateLimitingExtensions
{
    public const string AuthPolicy = "auth";

    private const int DefaultAuthPermitLimit = 10;

    public static IServiceCollection AddAuthRateLimiting(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            options.AddPolicy(AuthPolicy, httpContext =>
            {
                var permitLimit = httpContext.RequestServices
                    .GetRequiredService<IConfiguration>()
                    .GetValue("RateLimiting:AuthPermitLimit", DefaultAuthPermitLimit);

                return RateLimitPartition.GetFixedWindowLimiter(
                    httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = permitLimit,
                        Window = TimeSpan.FromMinutes(1)
                    });
            });
        });

        return services;
    }
}
