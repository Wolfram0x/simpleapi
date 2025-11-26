using Microsoft.AspNetCore.Builder;

namespace UserManagementAPI.Middleware;

public static class TokenValidationExtensions
{
    public static IApplicationBuilder UseTokenValidation(this IApplicationBuilder app)
    {
        return app.UseMiddleware<TokenValidationMiddleware>();
    }
}
