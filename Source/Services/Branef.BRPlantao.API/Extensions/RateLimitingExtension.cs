using Branef.BRPlantao.SharedKernel.Configurations;
using System.Threading.RateLimiting;

namespace Branef.BRPlantao.API.Extensions;

public static class RateLimitingExtension
{
    public static IServiceCollection AddRateLimiting(this IServiceCollection services, IConfiguration configuration, IWebHostEnvironment environment)
    {
        var rateLimitOptions = configuration.GetSection("RateLimiting").Get<RateLimitingOptions>() 
            ?? new RateLimitingOptions();

        var isDevelopment = environment.IsDevelopment();

        services.AddRateLimiter(options =>
        {
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
            {
                var permitLimit = isDevelopment ? rateLimitOptions.GlobalPermitLimit * 10 : rateLimitOptions.GlobalPermitLimit;
                
                return RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = permitLimit,
                        Window = TimeSpan.FromSeconds(rateLimitOptions.WindowSeconds),
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = rateLimitOptions.QueueLimit
                    });
            });

            options.AddPolicy("AuthPolicy", context =>
            {
                var permitLimit = isDevelopment ? rateLimitOptions.AuthPermitLimit * 5 : rateLimitOptions.AuthPermitLimit;
                
                return RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = permitLimit,
                        Window = TimeSpan.FromSeconds(rateLimitOptions.AuthWindowSeconds),
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = rateLimitOptions.AuthQueueLimit
                    });
            });

            options.AddPolicy("ApiPolicy", context =>
            {
                var permitLimit = isDevelopment ? rateLimitOptions.ApiPermitLimit * 5 : rateLimitOptions.ApiPermitLimit;
                
                return RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = permitLimit,
                        Window = TimeSpan.FromSeconds(rateLimitOptions.WindowSeconds),
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = rateLimitOptions.QueueLimit
                    });
            });

            options.AddPolicy("HealthCheckPolicy", context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 100,
                        Window = TimeSpan.FromSeconds(60),
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = 10
                    }));

            options.OnRejected = async (context, cancellationToken) =>
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                context.HttpContext.Response.ContentType = "application/json";
                
                int retryAfter;
                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfterTimeSpan))
                {
                    retryAfter = (int)retryAfterTimeSpan.TotalSeconds;
                }
                else
                {
                    retryAfter = rateLimitOptions.WindowSeconds;
                }
                
                context.HttpContext.Response.Headers.RetryAfter = retryAfter.ToString();
                
                var response = new
                {
                    Success = false,
                    Message = "Muitas requisições. Por favor, tente novamente mais tarde.",
                    RetryAfter = retryAfter
                };
                
                await context.HttpContext.Response.WriteAsJsonAsync(response, cancellationToken);
            };
        });

        return services;
    }
}

