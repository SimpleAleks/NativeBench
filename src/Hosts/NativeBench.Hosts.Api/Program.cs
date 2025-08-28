using System.Text.Json;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.Options;
using NativeBench.Hosts.Api.Endpoints;
using NativeBench.Infrastructure.ComponentRegistrar.ComponentRegistrars;
using NativeBench.Infrastructure.JsonContexts;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddNativeBenchComponents(builder.Configuration);
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.Configure<JsonOptions>(c =>
{
    c.SerializerOptions.TypeInfoResolverChain.Insert(0, NativeBenchJsonContext.Default);
});
builder.Services.AddTransient<JsonSerializerOptions>(sp =>
    sp.GetRequiredService<IOptions<JsonOptions>>().Value.SerializerOptions);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseExceptionHandler();

app.MapOrderGroup();
app.MapUserGroup();

app.Run();