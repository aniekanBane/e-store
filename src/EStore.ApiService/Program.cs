using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddProblemDetails();

builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference("/docs", options => options.Title = "EStore API Service");

    app.MapGet("/", () => Results.Redirect("/docs")).ExcludeFromDescription();
}
else
{
    app.MapGet("/", () => "API service is running.");
}

app.MapDefaultEndpoints();

await app.RunAsync();
