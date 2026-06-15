// Program.cs
// Purpose: API entry point — wires up middleware, MediatR, MassTransit, health checks for RiskScoring
// Part of: RiskScoring.API
// Created by: /sdd-init scaffold

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();

builder.Services.AddHealthChecks();

var app = builder.Build();
app.MapDefaultEndpoints();
app.MapHealthChecks("/health");

app.Run();
