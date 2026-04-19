using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MoniPipe.Api;
using MoniPipe.Api.Common;
using MoniPipe.Application;
using MoniPipe.Application.Abstractions;
using MoniPipe.Domain.Common;
using MoniPipe.Infrastructure;
using MoniPipe.Infrastructure.Runtime;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddInMemoryRunQueue();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        builder.Configuration.GetSection("Keycloak").Bind(options);
        options.MapInboundClaims = false;
        options.TokenValidationParameters.RoleClaimType = ClaimTypes.Role;
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(AuthPolicies.AnyAuthenticated, p => p.RequireAuthenticatedUser());
    options.AddPolicy(AuthPolicies.OperatorOrAdmin, p => p.RequireRole("operator", "admin"));
    options.AddPolicy(AuthPolicies.AdminOnly, p => p.RequireRole("admin"));
});

var corsOrigin = builder.Configuration.GetValue<string>("Cors:AllowedOrigin") ?? "http://localhost:5173";
builder.Services.AddCors(options =>
    options.AddDefaultPolicy(p => p.WithOrigins(corsOrigin).AllowAnyHeader().AllowAnyMethod().AllowCredentials()));

var app = builder.Build();

app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
{
    var feature = context.Features.Get<IExceptionHandlerFeature>();
    var error = new Error("server.unexpected", feature?.Error.Message ?? "Unexpected error.", ErrorType.Unexpected);
    var details = ResultExtensions.ToProblemDetails(error);
    context.Response.StatusCode = details.Status ?? StatusCodes.Status500InternalServerError;
    context.Response.ContentType = "application/problem+json";
    await context.Response.WriteAsJsonAsync(details);
}));

app.UseCors();

app.MapOpenApi();
app.MapScalarApiReference();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.Run();

namespace MoniPipe.Api
{
    /// <summary>Marker type for WebApplicationFactory in integration tests.</summary>
    public partial class Program;
}
