using Microsoft.AspNetCore.HttpLogging;
using Scalar.AspNetCore;
using StoreApp;
using StoreApp.Extensions;
using StoreApp.Ingredients;
using StoreApp.Products;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Configure the database
var connectionString = builder.Configuration.GetConnectionString("Store");
builder.Services.AddSqlServer<StoreDbContext>(connectionString);

builder.Services.AddHttpLogging(o =>
{
    if (builder.Environment.IsDevelopment())
    {
        o.CombineLogs = true;
        o.LoggingFields = HttpLoggingFields.ResponseBody | HttpLoggingFields.ResponseHeaders;
    }
});

var app = builder.Build();

// Migrate the database
if (app.Environment.IsDevelopment())
{
    await app.MigrateDatabaseAsync();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.Map("/", () => Results.Redirect("/scalar/v1"));

// Configure the APIs
app.MapProductEndpoints();

app.Run();
