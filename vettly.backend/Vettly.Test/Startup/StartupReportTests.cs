// <copyright file="StartupReportTests.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Test.Startup
{
    using Vettly.Service.Startup;

    /// <summary>Covers the startup report formatting and connection string redaction.</summary>
    public class StartupReportTests
    {
        /// <summary>Verifies every fact in the snapshot lands in the formatted lines in a stable order.</summary>
        [Fact]
        public void Format_WritesOneLinePerSection_WithAllStats()
        {
            var snapshot = new StartupSnapshot
            {
                Environment = "Production",
                Version = "1.0.0+abc1234",
                DatabaseTarget = "db,1433/VettlyDb",
                DatabaseLatency = TimeSpan.FromMilliseconds(42.4),
                AppliedMigrations = 57,
                PendingMigrations = 0,
                Users = 3,
                Workers = 1,
                Employers = 2,
                Admins = 1,
                Verifications = 4,
                HireRequests = 5,
                StorageProvider = "Minio",
                StorageEndpoint = "http://minio:9000",
                ListenUrls = "http://+:8080",
            };

            var lines = StartupReport.Format(snapshot);

            Assert.Equal(5, lines.Count);
            Assert.Equal("Vettly API starting. env=Production version=1.0.0+abc1234", lines[0]);
            Assert.Equal(
                "Database: connected. target=db,1433/VettlyDb latency=42ms migrations_applied=57 migrations_pending=0",
                lines[1]);
            Assert.Equal(
                "Stats: users=3 workers=1 employers=2 admins=1 verifications=4 hire_requests=5",
                lines[2]);
            Assert.Equal("Storage: provider=Minio endpoint=http://minio:9000", lines[3]);
            Assert.Equal("Vettly API ready. listening=http://+:8080", lines[4]);
        }

        /// <summary>Verifies the storage line omits the endpoint when the provider has none configured.</summary>
        [Fact]
        public void Format_OmitsStorageEndpoint_WhenEmpty()
        {
            var snapshot = new StartupSnapshot
            {
                Environment = "Development",
                Version = "dev",
                DatabaseTarget = "localhost/VettlyDb",
                DatabaseLatency = TimeSpan.Zero,
                AppliedMigrations = 0,
                PendingMigrations = 0,
                Users = 0,
                Workers = 0,
                Employers = 0,
                Admins = 0,
                Verifications = 0,
                HireRequests = 0,
                StorageProvider = "Database",
                StorageEndpoint = string.Empty,
                ListenUrls = "(default)",
            };

            var lines = StartupReport.Format(snapshot);

            Assert.Equal("Storage: provider=Database", lines[3]);
        }

        /// <summary>Verifies the database target never carries the password into the log.</summary>
        [Theory]
        [InlineData("Server=db,1433;Database=VettlyDb;User Id=sa;Password=Sup3r!Secret;TrustServerCertificate=True", "db,1433/VettlyDb")]
        [InlineData("Data Source=sql.local;Initial Catalog=Vettly;Pwd=x", "sql.local/Vettly")]
        [InlineData("Server=only-host;Password=abc", "only-host/?")]
        public void DescribeDatabaseTarget_StripsCredentials(string connectionString, string expected)
        {
            var target = StartupReport.DescribeDatabaseTarget(connectionString);

            Assert.Equal(expected, target);
            Assert.DoesNotContain("Secret", target, StringComparison.Ordinal);
            Assert.DoesNotContain("Pwd=x", target, StringComparison.Ordinal);
        }

        /// <summary>Verifies a missing connection string yields a readable placeholder rather than an exception.</summary>
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void DescribeDatabaseTarget_HandlesMissingConnectionString(string? connectionString)
        {
            Assert.Equal("(no connection string)", StartupReport.DescribeDatabaseTarget(connectionString));
        }

        /// <summary>Verifies an unparseable connection string still gets its password masked.</summary>
        [Fact]
        public void DescribeDatabaseTarget_MasksPassword_WhenNoServerOrDatabaseKeys()
        {
            var target = StartupReport.DescribeDatabaseTarget("Foo=bar;Password=hunter2");

            Assert.Equal("Foo=bar;Password=***", target);
        }
    }
}
