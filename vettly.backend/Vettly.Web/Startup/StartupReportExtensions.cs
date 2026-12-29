// <copyright file="StartupReportExtensions.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Web.Startup
{
    using System.Diagnostics;
    using System.Reflection;
    using Microsoft.EntityFrameworkCore;
    using Vettly.Data.Context;
    using Vettly.Dto.Configuration;
    using Vettly.Service.Startup;

    /// <summary>
    /// Gathers database, migration and row-count facts at boot and writes them to the log so a
    /// fresh container shows at a glance that the API came up and can reach its database.
    /// </summary>
    internal static class StartupReportExtensions
    {
        private const string LoggerCategory = "Vettly.Startup";

        /// <summary>
        /// Probes the database and logs the startup report. Throws if the database cannot be reached,
        /// so a misconfigured container fails fast instead of serving 500s.
        /// </summary>
        /// <param name="app">The built web application.</param>
        /// <returns>A task that completes once the report has been logged.</returns>
        public static async Task LogStartupReportAsync(this WebApplication app)
        {
            var logger = app.Services.GetRequiredService<ILoggerFactory>().CreateLogger(LoggerCategory);

            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<VettlyContext>();

            var target = StartupReport.DescribeDatabaseTarget(db.Database.GetConnectionString());
            var stopwatch = Stopwatch.StartNew();
            var canConnect = await db.Database.CanConnectAsync();
            stopwatch.Stop();

            if (!canConnect)
            {
                logger.LogCritical("Database: UNREACHABLE. target={Target} probe={LatencyMs}ms", target, stopwatch.ElapsedMilliseconds);
                throw new InvalidOperationException($"Cannot connect to database {target}.");
            }

            var storage = app.Configuration.GetSection("Values:Storage").Get<StorageSettings>() ?? new StorageSettings();

            var snapshot = new StartupSnapshot
            {
                Environment = app.Environment.EnvironmentName,
                Version = ResolveVersion(),
                DatabaseTarget = target,
                DatabaseLatency = stopwatch.Elapsed,
                AppliedMigrations = (await db.Database.GetAppliedMigrationsAsync()).Count(),
                PendingMigrations = (await db.Database.GetPendingMigrationsAsync()).Count(),
                Users = await db.Users.CountAsync(),
                Workers = await db.WorkerProfiles.CountAsync(),
                Employers = await db.EmployerProfiles.CountAsync(),
                Admins = await db.AdminProfiles.CountAsync(),
                Verifications = await db.Verifications.CountAsync(),
                HireRequests = await db.HireRequests.CountAsync(),
                StorageProvider = storage.Provider.ToString(),
                StorageEndpoint = storage.Endpoint,
                ListenUrls = app.Configuration["ASPNETCORE_URLS"] ?? app.Configuration["urls"] ?? "(default)",
            };

            foreach (var line in StartupReport.Format(snapshot))
            {
                logger.LogInformation("{StartupLine}", line);
            }
        }

        private static string ResolveVersion()
        {
            var assembly = Assembly.GetExecutingAssembly();
            return assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
                ?? assembly.GetName().Version?.ToString()
                ?? "unknown";
        }
    }
}
