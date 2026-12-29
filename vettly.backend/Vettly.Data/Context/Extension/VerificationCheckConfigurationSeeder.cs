// <copyright file="VerificationCheckConfigurationSeeder.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Data.Context.Extension
{
    using Microsoft.EntityFrameworkCore;
    using Vettly.Entities;
    using Vettly.Enums;

    internal static class VerificationCheckConfigurationSeeder
    {
        private const string SeederUser = "Vettly";

        public static async Task SeedAsync(VettlyContext context)
        {
            var defaults = DefaultEmployerCompanyChecks();
            var obsoleteDirectorChecks = await context.VerificationCheckConfigurations
                .Where(config => config.SubjectType == VerificationSubjectType.EmployerCompanyDirector)
                .ToListAsync();
            foreach (var check in obsoleteDirectorChecks)
            {
                check.IsEnabled = false;
                check.IsRequired = false;
                check.UpdatedUser = SeederUser;
                check.UpdatedDate = DateTime.UtcNow;
            }

            foreach (var check in defaults)
            {
                var existing = await context.VerificationCheckConfigurations
                    .FirstOrDefaultAsync(
                        config => config.SubjectType == check.SubjectType &&
                            config.CheckType == check.CheckType);

                if (existing == null)
                {
                    context.VerificationCheckConfigurations.Add(check);
                    continue;
                }

                existing.ProviderType = check.ProviderType;
                existing.ProviderReportType = check.ProviderReportType;
                existing.DisplayLabel = check.DisplayLabel;
                existing.IsEnabled = check.IsEnabled;
                existing.IsRequired = check.IsRequired;
                existing.DisplayOrder = check.DisplayOrder;
                existing.FreshnessDays = check.FreshnessDays;
                existing.MaxRetries = check.MaxRetries;
                existing.CooldownSeconds = check.CooldownSeconds;
                existing.RequiresCompanyDocumentsSubmitted = check.RequiresCompanyDocumentsSubmitted;
                existing.IsBillable = check.IsBillable;
                existing.UpdatedUser = SeederUser;
                existing.UpdatedDate = DateTime.UtcNow;
            }

            await context.SaveChangesAsync();
        }

        private static List<VerificationCheckConfigurationEntity> DefaultEmployerCompanyChecks()
        {
            var now = DateTime.UtcNow;
            return
            [
                Create(1, VerificationSubjectType.EmployerCompany, VerificationCheckType.CipcCompanyMatch, VerificationProviderType.VerifyNow, "cipc_company_match", "CIPC company match", requiresDocuments: true, isBillable: true, now),
                Create(2, VerificationSubjectType.EmployerCompany, VerificationCheckType.ManualDocumentReview, VerificationProviderType.Manual, "company_document", "Company documents", requiresDocuments: false, isBillable: false, now),
            ];
        }

        private static VerificationCheckConfigurationEntity Create(
            int displayOrder,
            VerificationSubjectType subjectType,
            VerificationCheckType checkType,
            VerificationProviderType providerType,
            string providerReportType,
            string displayLabel,
            bool requiresDocuments,
            bool isBillable,
            DateTime now)
        {
            return new VerificationCheckConfigurationEntity
            {
                SubjectType = subjectType,
                CheckType = checkType,
                ProviderType = providerType,
                ProviderReportType = providerReportType,
                DisplayLabel = displayLabel,
                IsEnabled = true,
                IsRequired = true,
                DisplayOrder = displayOrder,
                FreshnessDays = 30,
                MaxRetries = 3,
                CooldownSeconds = 60,
                RequiresCompanyDocumentsSubmitted = requiresDocuments,
                IsBillable = isBillable,
                CreatedUser = SeederUser,
                CreatedDate = now,
            };
        }
    }
}
