// Program.cs
// Purpose: YARP reverse proxy entry point — loads route configuration and forwards to downstream services
// Part of: LoanPlatform.Gateway
// Created by: /sdd-init scaffold

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

builder.Services.AddHealthChecks();

var app = builder.Build();
app.MapDefaultEndpoints();
app.MapHealthChecks("/health");
app.MapReverseProxy();

app.Run();
