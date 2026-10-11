// <copyright file="Program.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Vettly.Data.Context;
using Vettly.Web.Filters;
using Vettly.Web.ServiceExtensions;
using Vettly.Web.Startup;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers(options =>
{
    options.Filters.Add<FluentValidationActionFilter>();
})
.AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddIndex(builder.Configuration);

var app = builder.Build();

// Run pending migrations and runtime seed data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<VettlyContext>();
    await db.Database.MigrateAsync();
    await VettlyContext.SeedAsync(db);
}

// Log connectivity, migration state and basic row counts so container logs show the API is healthy.
await app.LogStartupReportAsync();

// Configure the HTTP request pipeline.
app.UseCorrelationId();
app.UseGlobalExceptionHandling();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors(CorsServiceExtension.PolicyName);

app.UseAuthentication();
app.UseAccountStatusGuard();
app.UseAuthorization();

app.MapControllers();

app.Run();
