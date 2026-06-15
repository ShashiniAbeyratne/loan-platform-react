// Program.cs
// Purpose: API entry point — wires up middleware, MediatR, MassTransit, health checks
// Part of: LoanApplication.API
// Created by: /sdd-init scaffold

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();

builder.Services.AddHealthChecks();

var app = builder.Build();
app.MapDefaultEndpoints();
app.MapHealthChecks("/health");

app.Run();
