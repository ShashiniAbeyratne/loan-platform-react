// Program.cs
// Purpose: API entry point — wires up ASP.NET Core Identity, Duende IdentityServer, health checks
// Part of: LoanPlatform.Identity
// Created by: /sdd-init scaffold

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();

builder.Services.AddHealthChecks();

var app = builder.Build();
app.MapDefaultEndpoints();
app.MapHealthChecks("/health");

app.Run();
