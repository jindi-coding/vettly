// <copyright file="StartupSnapshot.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service.Startup
{
    /// <summary>
    /// Point-in-time facts gathered when the API boots, used to write the startup report to the log.
    /// </summary>
    public sealed class StartupSnapshot
    {
        /// <summary>Gets the ASP.NET Core environment name (e.g. Production).</summary>
        public required string Environment { get; init; }

        /// <summary>Gets the informational version of the API assembly.</summary>
        public required string Version { get; init; }

        /// <summary>Gets the SQL Server host and database name, with credentials stripped.</summary>
        public required string DatabaseTarget { get; init; }

        /// <summary>Gets how long the connectivity probe took.</summary>
        public required TimeSpan DatabaseLatency { get; init; }

        /// <summary>Gets the number of migrations applied to the database.</summary>
        public required int AppliedMigrations { get; init; }

        /// <summary>Gets the number of migrations still pending (should be zero after startup).</summary>
        public required int PendingMigrations { get; init; }

        /// <summary>Gets the total identity users.</summary>
        public required int Users { get; init; }

        /// <summary>Gets the worker profile count.</summary>
        public required int Workers { get; init; }

        /// <summary>Gets the employer profile count.</summary>
        public required int Employers { get; init; }

        /// <summary>Gets the admin profile count.</summary>
        public required int Admins { get; init; }

        /// <summary>Gets the verification count.</summary>
        public required int Verifications { get; init; }

        /// <summary>Gets the hire request count.</summary>
        public required int HireRequests { get; init; }

        /// <summary>Gets the configured file storage provider name.</summary>
        public required string StorageProvider { get; init; }

        /// <summary>Gets the configured storage endpoint, empty when the provider needs none.</summary>
        public required string StorageEndpoint { get; init; }

        /// <summary>Gets the URLs Kestrel listens on.</summary>
        public required string ListenUrls { get; init; }
    }
}
