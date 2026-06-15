// Program.cs
// Purpose: Service entry point — registers document storage, MassTransit consumers, health checks
// Part of: DocumentManagement.Service
// Created by: /sdd-init scaffold

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();

builder.Services.AddHealthChecks();

var app = builder.Build();
app.MapDefaultEndpoints();
app.MapHealthChecks("/health");

app.Run();
