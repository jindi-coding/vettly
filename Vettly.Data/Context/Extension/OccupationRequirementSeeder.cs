// <copyright file="OccupationRequirementSeeder.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Data.Context.Extension
{
    using Microsoft.EntityFrameworkCore;
    using Vettly.Entities;
    using Vettly.Enums;

    internal static class OccupationRequirementSeeder
    {
        public static async Task SeedAsync(VettlyContext context)
        {
            var techCategory = await context.OccupationCategories.FirstOrDefaultAsync(c => c.Code == "X9M4Q");
            var transportCategory = await context.OccupationCategories.FirstOrDefaultAsync(c => c.Code == "A7K2P");
            var domesticCategory = await context.OccupationCategories.FirstOrDefaultAsync(c => c.Code == "B3Z8L");
            var logisticsCategory = await context.OccupationCategories.FirstOrDefaultAsync(c => c.Code == "L4W7D");
            var careCategory = await context.OccupationCategories.FirstOrDefaultAsync(c => c.Code == "C2S9P");
            var hospitalityCategory = await context.OccupationCategories.FirstOrDefaultAsync(c => c.Code == "H1T6Y");
            var personalCareCategory = await context.OccupationCategories.FirstOrDefaultAsync(c => c.Code == "P6C4R");

            var forkliftOperator = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "F7L9O");
            var childCaregiver = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "C6C3G");
            var bartender = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "B4T9D");
            var cook = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "C6K8W");
            var restaurantSupervisor = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "R8S6V");
            var auPair = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "A5P8R");
            var babysitter = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "B6S9T");
            var ecdPractitioner = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "E7D3P");
            var barber = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "B7R2B");
            var hairStylist = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "H5S8T");

            var now = DateTime.UtcNow;
            const string seeder = "Vettly";

            // Identity, CriminalCheck, and DriverLicense are document-level requirements handled
            // by the worker documents page. They are not seeded here to avoid duplication in the
            // certifications flow.
            var requirements = new List<OccupationVerificationRequirementEntity>
            {
                Req(techCategory?.Id, null, "tech-capability-profile", "Capability Profile", OccupationRequirementType.CapabilityProfile, OccupationRequirementLevel.Required, true, false, true, true, true, 1, seeder, now),
                Req(techCategory?.Id, null, "tech-trade-cert", "Trade Certificate", OccupationRequirementType.TradeCertificate, OccupationRequirementLevel.Required, true, false, true, true, true, 2, seeder, now),
                Req(techCategory?.Id, null, "tech-work-experience", "Proof of Work Experience", OccupationRequirementType.WorkExperience, OccupationRequirementLevel.Recommended, false, true, false, true, true, 3, seeder, now),
                Req(techCategory?.Id, null, "tech-tool-availability", "Own Tools Declaration", OccupationRequirementType.ToolAvailability, OccupationRequirementLevel.Optional, false, false, false, true, false, 4, seeder, now),
                Req(techCategory?.Id, null, "tech-first-aid", "First Aid Certificate", OccupationRequirementType.FirstAidCertificate, OccupationRequirementLevel.Recommended, false, true, false, true, true, 5, seeder, now),

                Req(transportCategory?.Id, null, "transport-driving-record", "Driving Record", OccupationRequirementType.DrivingRecord, OccupationRequirementLevel.Recommended, false, true, true, true, true, 1, seeder, now),
                Req(transportCategory?.Id, null, "transport-pdp", "Professional Driving Permit (PDP)", OccupationRequirementType.PDP, OccupationRequirementLevel.Recommended, false, true, true, true, true, 2, seeder, now),
                Req(transportCategory?.Id, null, "transport-capability-profile", "Capability Profile", OccupationRequirementType.CapabilityProfile, OccupationRequirementLevel.Required, true, false, true, true, true, 3, seeder, now),

                Req(domesticCategory?.Id, null, "domestic-capability-profile", "Capability Profile", OccupationRequirementType.CapabilityProfile, OccupationRequirementLevel.Required, true, false, true, true, true, 1, seeder, now),
                Req(domesticCategory?.Id, null, "domestic-reference", "Reference Letter", OccupationRequirementType.Reference, OccupationRequirementLevel.Recommended, false, true, false, true, true, 2, seeder, now),

                Req(logisticsCategory?.Id, null, "logistics-capability-profile", "Capability Profile", OccupationRequirementType.CapabilityProfile, OccupationRequirementLevel.Required, true, false, true, true, true, 1, seeder, now),
                Req(logisticsCategory?.Id, null, "logistics-first-aid", "First Aid Certificate", OccupationRequirementType.FirstAidCertificate, OccupationRequirementLevel.Recommended, false, true, false, true, true, 2, seeder, now),
                Req(logisticsCategory?.Id, forkliftOperator?.Id, "forklift-cert", "Forklift Operator Certificate", OccupationRequirementType.ForkliftCertificate, OccupationRequirementLevel.Required, true, false, true, true, true, 1, seeder, now),

                Req(careCategory?.Id, null, "care-first-aid", "First Aid Certificate", OccupationRequirementType.FirstAidCertificate, OccupationRequirementLevel.Required, true, false, true, true, true, 1, seeder, now),
                Req(careCategory?.Id, null, "care-capability-profile", "Capability Profile", OccupationRequirementType.CapabilityProfile, OccupationRequirementLevel.Required, true, false, true, true, true, 2, seeder, now),
                Req(careCategory?.Id, null, "care-reference", "Reference Letter", OccupationRequirementType.Reference, OccupationRequirementLevel.Recommended, false, true, false, true, true, 3, seeder, now),
                Req(careCategory?.Id, childCaregiver?.Id, "child-caregiver-childcare-cert", "Childcare / ECD Certificate", OccupationRequirementType.TradeCertificate, OccupationRequirementLevel.Recommended, false, true, true, true, true, 1, seeder, now),
                Req(careCategory?.Id, childCaregiver?.Id, "child-caregiver-pediatric-first-aid", "Paediatric First Aid Certificate", OccupationRequirementType.FirstAidCertificate, OccupationRequirementLevel.Required, true, false, true, true, true, 2, seeder, now),

                Req(hospitalityCategory?.Id, null, "hospitality-food-safety", "Food Safety Certificate", OccupationRequirementType.FoodSafetyCertificate, OccupationRequirementLevel.Required, true, false, true, true, true, 1, seeder, now),
                Req(hospitalityCategory?.Id, null, "hospitality-capability-profile", "Capability Profile", OccupationRequirementType.CapabilityProfile, OccupationRequirementLevel.Required, true, false, true, true, true, 2, seeder, now),

                Req(personalCareCategory?.Id, null, "personal-care-capability-profile", "Capability Profile", OccupationRequirementType.CapabilityProfile, OccupationRequirementLevel.Required, true, false, true, true, true, 1, seeder, now),
                Req(personalCareCategory?.Id, null, "personal-care-reference", "Reference Letter", OccupationRequirementType.Reference, OccupationRequirementLevel.Recommended, false, true, false, true, true, 2, seeder, now),
                Req(personalCareCategory?.Id, null, "personal-care-work-experience", "Proof of Work Experience", OccupationRequirementType.WorkExperience, OccupationRequirementLevel.Recommended, false, true, false, true, true, 3, seeder, now),

                // Hospitality — Bartender (responsible alcohol service on top of category food-safety)
                Req(hospitalityCategory?.Id, bartender?.Id, "bartender-alcohol-service", "Responsible Alcohol Service", OccupationRequirementType.TradeCertificate, OccupationRequirementLevel.Recommended, false, true, true, true, true, 1, seeder, now),

                // Hospitality — Cook (cookery qualification on top of category food-safety)
                Req(hospitalityCategory?.Id, cook?.Id, "cook-cookery-cert", "Hospitality / Cookery Certificate", OccupationRequirementType.TradeCertificate, OccupationRequirementLevel.Recommended, false, true, true, true, true, 1, seeder, now),

                // Hospitality — Restaurant Supervisor (management qualification + qualification check)
                Req(hospitalityCategory?.Id, restaurantSupervisor?.Id, "supervisor-management-cert", "Supervisory Management Certificate", OccupationRequirementType.TradeCertificate, OccupationRequirementLevel.Recommended, false, true, true, true, true, 1, seeder, now),

                // Care — Au Pair (police clearance + child protection are mandatory over the category default)
                Req(careCategory?.Id, auPair?.Id, "au-pair-police-clearance", "Police Clearance Certificate", OccupationRequirementType.CriminalCheck, OccupationRequirementLevel.Required, true, false, true, true, true, 1, seeder, now),
                Req(careCategory?.Id, auPair?.Id, "au-pair-child-protection", "Child Protection Training", OccupationRequirementType.TradeCertificate, OccupationRequirementLevel.Recommended, false, true, true, true, true, 2, seeder, now),

                // Care — Babysitter
                Req(careCategory?.Id, babysitter?.Id, "babysitter-police-clearance", "Police Clearance Certificate", OccupationRequirementType.CriminalCheck, OccupationRequirementLevel.Recommended, false, true, true, true, true, 1, seeder, now),

                // Care — ECD Practitioner
                Req(careCategory?.Id, ecdPractitioner?.Id, "ecd-qualification", "ECD Level 4 / NQF4 Certificate", OccupationRequirementType.TradeCertificate, OccupationRequirementLevel.Required, true, false, true, true, true, 1, seeder, now),
                Req(careCategory?.Id, ecdPractitioner?.Id, "ecd-police-clearance", "Police Clearance Certificate", OccupationRequirementType.CriminalCheck, OccupationRequirementLevel.Required, true, false, true, true, true, 2, seeder, now),
                Req(careCategory?.Id, ecdPractitioner?.Id, "ecd-child-protection", "Child Protection Training Certificate", OccupationRequirementType.TradeCertificate, OccupationRequirementLevel.Required, true, false, true, true, true, 3, seeder, now),

                Req(personalCareCategory?.Id, barber?.Id, "barber-trade-cert", "Barbering Certificate", OccupationRequirementType.TradeCertificate, OccupationRequirementLevel.Recommended, false, true, true, true, true, 1, seeder, now),
                Req(personalCareCategory?.Id, hairStylist?.Id, "hair-stylist-trade-cert", "Hairdressing / Cosmetology Certificate", OccupationRequirementType.TradeCertificate, OccupationRequirementLevel.Recommended, false, true, true, true, true, 1, seeder, now),
            };

            var existingCodes = await context.OccupationVerificationRequirements
                .Select(requirement => requirement.RequirementCode)
                .ToListAsync();
            var existingCodeSet = existingCodes.ToHashSet(StringComparer.OrdinalIgnoreCase);
            var missingRequirements = requirements
                .Where(requirement => !existingCodeSet.Contains(requirement.RequirementCode))
                .ToList();

            if (missingRequirements.Count > 0)
            {
                await context.OccupationVerificationRequirements.AddRangeAsync(missingRequirements);
                await context.SaveChangesAsync();
            }
        }

        private static OccupationVerificationRequirementEntity Req(
            int? categoryId,
            int? occupationId,
            string code,
            string name,
            OccupationRequirementType type,
            OccupationRequirementLevel level,
            bool mandatory,
            bool recommended,
            bool appliesToVerification,
            bool appliesToProfile,
            bool appliesToTrust,
            int order,
            string user,
            DateTime now) =>
            new()
            {
                OccupationCategoryId = categoryId,
                OccupationId = occupationId,
                RequirementCode = code,
                RequirementName = name,
                RequirementType = type,
                RequirementLevel = level,
                IsMandatory = mandatory,
                IsRecommended = recommended,
                AppliesToVerification = appliesToVerification,
                AppliesToProfileCompleteness = appliesToProfile,
                AppliesToTrustScore = appliesToTrust,
                DisplayOrder = order,
                CreatedUser = user,
                CreatedDate = now,
                IsActive = true,
            };
    }
}
