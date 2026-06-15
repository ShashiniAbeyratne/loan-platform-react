// Program.cs
// Purpose: Service entry point — registers MassTransit consumers, email provider, health checks
// Part of: Notifications.Service
// Created by: /sdd-init scaffold

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();

builder.Services.AddHealthChecks();

var app = builder.Build();
app.MapDefaultEndpoints();
app.MapHealthChecks("/health");

app.Run();
