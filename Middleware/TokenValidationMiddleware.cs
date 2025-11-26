using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace UserManagementAPI.Middleware;

public class TokenValidationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<TokenValidationMiddleware> _logger;
    private readonly HashSet<string> _validTokens;

    public TokenValidationMiddleware(RequestDelegate next, ILogger<TokenValidationMiddleware> logger, IConfiguration configuration)
    {
        _next = next;
        _logger = logger;

        var tokens = configuration.GetSection("ValidTokens").Get<string[]>() ?? Array.Empty<string>();
        _validTokens = new HashSet<string>(tokens, StringComparer.Ordinal);
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Only validate API routes
        if (!context.Request.Path.StartsWithSegments("/api", StringComparison.OrdinalIgnoreCase))
        {
            await _next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue("Authorization", out var authHeaders))
        {
            _logger.LogWarning("Missing Authorization header");
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.Headers.Append("WWW-Authenticate", "Bearer");
            await context.Response.WriteAsync("Unauthorized: missing Authorization header");
            return;
        }

        var authHeader = authHeaders.FirstOrDefault() ?? string.Empty;
        if (!authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogWarning("Invalid Authorization header format");
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.Headers.Append("WWW-Authenticate", "Bearer");
            await context.Response.WriteAsync("Unauthorized: invalid Authorization header format");
            return;
        }

        var token = authHeader.Substring("Bearer ".Length).Trim();
        if (string.IsNullOrEmpty(token) || !_validTokens.Contains(token))
        {
            _logger.LogWarning("Invalid token provided");
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.Headers.Append("WWW-Authenticate", "Bearer error=\"invalid_token\"");
            await context.Response.WriteAsync("Unauthorized: invalid token");
            return;
        }

        // Token valid, continue
        await _next(context);
    }
}
