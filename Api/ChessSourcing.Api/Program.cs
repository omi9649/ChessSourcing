using ChessSourcing.ServiceDefaults;
using Common.Infrastructure.Extensions;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddOpenApi();

builder.Services.InstallModulesFromAssemblies(
    builder.Configuration, 
    [ 
        Game.Infrastructure.AssemblyReference.Assembly 
    ]);

var app = builder.Build();

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.Run();
