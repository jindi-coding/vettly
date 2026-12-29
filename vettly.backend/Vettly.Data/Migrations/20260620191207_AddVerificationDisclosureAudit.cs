// <copyright file="20260620191207_AddVerificationDisclosureAudit.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

namespace Vettly.Data.Migrations
{
    using System;
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class AddVerificationDisclosureAudit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Idempotent guards: a prior run may have partially applied this migration
            // without recording it in __EFMigrationsHistory, leaving some objects already
            // present. Re-adding them raises SQL error 2705. Guard every object so the
            // migration is safe to (re-)apply against any partial state.
            AddColumnIfMissing(migrationBuilder, "VerificationRequest", "ConfidenceScore", "decimal(5,2) NULL");
            AddColumnIfMissing(migrationBuilder, "VerificationRequest", "IdempotencyKey", "nvarchar(120) NOT NULL DEFAULT ''");
            AddColumnIfMissing(migrationBuilder, "VerificationRequest", "ProviderHttpStatusCode", "int NULL");
            AddColumnIfMissing(migrationBuilder, "VerificationRequest", "ProviderRequestId", "nvarchar(160) NULL");
            AddColumnIfMissing(migrationBuilder, "VerificationRequest", "ProviderTransactionId", "nvarchar(160) NULL");
            AddColumnIfMissing(migrationBuilder, "VerificationRequest", "RequestJson", "nvarchar(max) NULL");
            AddColumnIfMissing(migrationBuilder, "VerificationRequest", "ResponseJson", "nvarchar(max) NULL");
            AddColumnIfMissing(migrationBuilder, "VerificationRequest", "RetryCount", "int NOT NULL DEFAULT 0");

            migrationBuilder.Sql(@"
IF OBJECT_ID(N'[SensitiveDataAccessLog]', N'U') IS NULL
BEGIN
    CREATE TABLE [SensitiveDataAccessLog] (
        [Id] int NOT NULL IDENTITY(1, 1),
        [UserId] nvarchar(450) NOT NULL,
        [TargetUserId] nvarchar(450) NULL,
        [WorkerProfileId] int NULL,
        [EntityType] nvarchar(120) NOT NULL,
        [EntityId] nvarchar(120) NOT NULL,
        [AccessType] nvarchar(120) NOT NULL,
        [Purpose] nvarchar(500) NOT NULL,
        [IpAddress] nvarchar(80) NOT NULL,
        [UserAgent] nvarchar(500) NOT NULL,
        [WasAllowed] bit NOT NULL,
        [DenialReason] nvarchar(500) NULL,
        [CreatedUser] nvarchar(max) NOT NULL,
        [UpdatedUser] nvarchar(max) NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [UpdatedDate] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_SensitiveDataAccessLog] PRIMARY KEY ([Id])
    );
END;");

            migrationBuilder.Sql(@"
IF OBJECT_ID(N'[VerificationDisclosure]', N'U') IS NULL
BEGIN
    CREATE TABLE [VerificationDisclosure] (
        [Id] int NOT NULL IDENTITY(1, 1),
        [WorkerProfileId] int NOT NULL,
        [EmployerUserId] nvarchar(450) NOT NULL,
        [VerificationRecordId] int NULL,
        [DocumentId] int NULL,
        [DisclosureType] nvarchar(120) NOT NULL,
        [Purpose] nvarchar(500) NOT NULL,
        [WorkerConsented] bit NOT NULL,
        [ConsentedAt] datetime2 NULL,
        [DisclosedAt] datetime2 NOT NULL,
        [ExpiresAt] datetime2 NULL,
        [DisclosedByUserId] nvarchar(450) NOT NULL,
        [CreatedUser] nvarchar(max) NOT NULL,
        [UpdatedUser] nvarchar(max) NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [UpdatedDate] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_VerificationDisclosure] PRIMARY KEY ([Id])
    );
END;");

            CreateIndexIfMissing(migrationBuilder, "VerificationRequest", "IX_VerificationRequest_IdempotencyKey", "[IdempotencyKey]");
            CreateIndexIfMissing(migrationBuilder, "VerificationRequest", "IX_VerificationRequest_ProviderTransactionId", "[ProviderTransactionId]");
            CreateIndexIfMissing(migrationBuilder, "SensitiveDataAccessLog", "IX_SensitiveDataAccessLog_CreatedDate", "[CreatedDate]");
            CreateIndexIfMissing(migrationBuilder, "SensitiveDataAccessLog", "IX_SensitiveDataAccessLog_TargetUserId", "[TargetUserId]");
            CreateIndexIfMissing(migrationBuilder, "SensitiveDataAccessLog", "IX_SensitiveDataAccessLog_UserId", "[UserId]");
            CreateIndexIfMissing(migrationBuilder, "SensitiveDataAccessLog", "IX_SensitiveDataAccessLog_WasAllowed", "[WasAllowed]");
            CreateIndexIfMissing(migrationBuilder, "SensitiveDataAccessLog", "IX_SensitiveDataAccessLog_WorkerProfileId", "[WorkerProfileId]");
            CreateIndexIfMissing(migrationBuilder, "VerificationDisclosure", "IX_VerificationDisclosure_DisclosedAt", "[DisclosedAt]");
            CreateIndexIfMissing(migrationBuilder, "VerificationDisclosure", "IX_VerificationDisclosure_EmployerUserId", "[EmployerUserId]");
            CreateIndexIfMissing(migrationBuilder, "VerificationDisclosure", "IX_VerificationDisclosure_ExpiresAt", "[ExpiresAt]");
            CreateIndexIfMissing(migrationBuilder, "VerificationDisclosure", "IX_VerificationDisclosure_WorkerProfileId", "[WorkerProfileId]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DropIndexIfExists(migrationBuilder, "VerificationRequest", "IX_VerificationRequest_IdempotencyKey");
            DropIndexIfExists(migrationBuilder, "VerificationRequest", "IX_VerificationRequest_ProviderTransactionId");

            migrationBuilder.Sql("IF OBJECT_ID(N'[SensitiveDataAccessLog]', N'U') IS NOT NULL DROP TABLE [SensitiveDataAccessLog];");
            migrationBuilder.Sql("IF OBJECT_ID(N'[VerificationDisclosure]', N'U') IS NOT NULL DROP TABLE [VerificationDisclosure];");

            DropColumnIfExists(migrationBuilder, "VerificationRequest", "ConfidenceScore");
            DropColumnIfExists(migrationBuilder, "VerificationRequest", "IdempotencyKey");
            DropColumnIfExists(migrationBuilder, "VerificationRequest", "ProviderHttpStatusCode");
            DropColumnIfExists(migrationBuilder, "VerificationRequest", "ProviderRequestId");
            DropColumnIfExists(migrationBuilder, "VerificationRequest", "ProviderTransactionId");
            DropColumnIfExists(migrationBuilder, "VerificationRequest", "RequestJson");
            DropColumnIfExists(migrationBuilder, "VerificationRequest", "ResponseJson");
            DropColumnIfExists(migrationBuilder, "VerificationRequest", "RetryCount");
        }

        private static void AddColumnIfMissing(MigrationBuilder migrationBuilder, string table, string column, string definition)
        {
            migrationBuilder.Sql(
                $"IF COL_LENGTH(N'[{table}]', N'{column}') IS NULL " +
                $"ALTER TABLE [{table}] ADD [{column}] {definition};");
        }

        private static void CreateIndexIfMissing(MigrationBuilder migrationBuilder, string table, string indexName, string columns)
        {
            migrationBuilder.Sql(
                $"IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'{indexName}' AND object_id = OBJECT_ID(N'[{table}]')) " +
                $"CREATE INDEX [{indexName}] ON [{table}] ({columns});");
        }

        private static void DropColumnIfExists(MigrationBuilder migrationBuilder, string table, string column)
        {
            migrationBuilder.Sql(
                $"IF COL_LENGTH(N'[{table}]', N'{column}') IS NOT NULL " +
                $"ALTER TABLE [{table}] DROP COLUMN [{column}];");
        }

        private static void DropIndexIfExists(MigrationBuilder migrationBuilder, string table, string indexName)
        {
            migrationBuilder.Sql(
                $"IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'{indexName}' AND object_id = OBJECT_ID(N'[{table}]')) " +
                $"DROP INDEX [{indexName}] ON [{table}];");
        }
    }
}
