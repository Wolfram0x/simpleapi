using UserManagementAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// Each function call goes Extensions -> Middleware on the Middleware folder!
// Exception handling is earliest so it can catch downstream exceptions
app.UseExceptionHandling();

// Token validation for /api routes
app.UseTokenValidation();

// Request/response logging
app.UseRequestResponseLogging();

app.MapControllers();
app.MapOpenApi();

app.Run();