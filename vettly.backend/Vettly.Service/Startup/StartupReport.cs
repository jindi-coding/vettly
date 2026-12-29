// <copyright file="StartupReport.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service.Startup
{
    using System.Globalization;
    using System.Text.RegularExpressions;

    /// <summary>
    /// Formats a <see cref="StartupSnapshot"/> into the lines written to the log on boot.
    /// Pure so it can be unit tested without a database.
    /// </summary>
    public static class StartupReport
    {
        private static readonly Regex PasswordPattern = new(
            @"(Password|Pwd)\s*=\s*[^;]*",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        /// <summary>
        /// Builds the startup report lines, in the order they should be logged.
        /// </summary>
        /// <param name="snapshot">The facts gathered at boot.</param>
        /// <returns>One log line per entry.</returns>
        public static IReadOnlyList<string> Format(StartupSnapshot snapshot)
        {
            ArgumentNullException.ThrowIfNull(snapshot);

            var latencyMs = Math.Round(snapshot.DatabaseLatency.TotalMilliseconds).ToString(CultureInfo.InvariantCulture);
            var storage = string.IsNullOrWhiteSpace(snapshot.StorageEndpoint)
                ? $"Storage: provider={snapshot.StorageProvider}"
                : $"Storage: provider={snapshot.StorageProvider} endpoint={snapshot.StorageEndpoint}";

            return
            [
                $"Vettly API starting. env={snapshot.Environment} version={snapshot.Version}",
                $"Database: connected. target={snapshot.DatabaseTarget} latency={latencyMs}ms migrations_applied={snapshot.AppliedMigrations} migrations_pending={snapshot.PendingMigrations}",
                $"Stats: users={snapshot.Users} workers={snapshot.Workers} employers={snapshot.Employers} admins={snapshot.Admins} verifications={snapshot.Verifications} hire_requests={snapshot.HireRequests}",
                storage,
                $"Vettly API ready. listening={snapshot.ListenUrls}",
            ];
        }

        /// <summary>
        /// Reduces a SQL Server connection string to <c>server/database</c> with the password removed.
        /// </summary>
        /// <param name="connectionString">The raw connection string, may be null.</param>
        /// <returns>A safe-to-log target description.</returns>
        public static string DescribeDatabaseTarget(string? connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                return "(no connection string)";
            }

            string? server = null;
            string? database = null;

            foreach (var part in connectionString.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                var separator = part.IndexOf('=', StringComparison.Ordinal);
                if (separator <= 0)
                {
                    continue;
                }

                var key = part[..separator].Trim();
                var value = part[(separator + 1)..].Trim();

                if (key.Equals("Server", StringComparison.OrdinalIgnoreCase) ||
                    key.Equals("Data Source", StringComparison.OrdinalIgnoreCase))
                {
                    server = value;
                }
                else if (key.Equals("Database", StringComparison.OrdinalIgnoreCase) ||
                         key.Equals("Initial Catalog", StringComparison.OrdinalIgnoreCase))
                {
                    database = value;
                }
            }

            if (server is null && database is null)
            {
                return PasswordPattern.Replace(connectionString, "$1=***");
            }

            return $"{server ?? "?"}/{database ?? "?"}";
        }
    }
}
