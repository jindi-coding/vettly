// <copyright file="OccupationPricingSeeder.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Data.Context.Extension
{
    using Microsoft.EntityFrameworkCore;
    using Vettly.Entities;
    using Vettly.Enums;

    internal static class OccupationPricingSeeder
    {
        public static async Task SeedAsync(VettlyContext context)
        {
            var occupations = await context.Occupations
                .Where(o => o.IsActive)
                .ToDictionaryAsync(o => o.Code);
            var existingPricings = await context.OccupationPricings
                .Include(p => p.VerificationChecks)
                .ToDictionaryAsync(p => p.Occupation.Id);
            var now = DateTime.UtcNow;
            const string seeder = "Vettly";

            var pricingSpecs = new Dictionary<string, Func<IEnumerable<OccupationVerificationCheckConfigEntity>>>
            {
                ["J5N0C"] = Transport,  // E-hailing Driver
                ["K8L3M"] = Transport,  // Courier Driver
                ["T4R7D"] = Transport,  // Truck Driver
                ["X1T9D"] = Transport,  // Taxi Driver
                ["E2L5C"] = Technical,  // Electrician
                ["P9L6B"] = Technical,  // Plumber
                ["M3C7H"] = Technical,  // Mechanic
                ["T8N4K"] = Technical,  // Technician
                ["D4C7L"] = Standard,   // Cleaner
                ["G8R2M"] = Standard,   // Gardener
                ["C1T5K"] = Standard,   // Caretaker
                ["W2H4R"] = Standard,   // Warehouse Worker
                ["F7L9O"] = Logistics,  // Forklift Operator
                ["C4R7G"] = Care,       // Caregiver
                ["C9H2W"] = Care,       // Childcare Worker
                ["C6C3G"] = Care,       // Child Caregiver
                ["A5P8R"] = Care,       // Au Pair
                ["B6S9T"] = Care,       // Babysitter
                ["E7D3P"] = Care,       // ECD Practitioner
                ["W8T3R"] = Standard,        // Waiter/Waitress
                ["C2H6F"] = Standard,        // Chef
                ["B3R5A"] = Standard,        // Barista
                ["B4T9D"] = Standard,        // Bartender
                ["K5T2A"] = Standard,        // Kitchen Assistant
                ["C6K8W"] = Standard,        // Cook
                ["C7G3A"] = Standard,        // Catering Assistant
                ["R8S6V"] = Supervisory,     // Restaurant Supervisor
                ["B7R2B"] = PersonalCare, // Barber
                ["H5S8T"] = PersonalCare, // Hair Stylist
            };

            foreach (var occupation in occupations.Values)
            {
                var checksFactory = pricingSpecs.TryGetValue(occupation.Code, out var configuredChecks)
                    ? configuredChecks
                    : Standard;
                var checks = checksFactory().ToList();
                if (!existingPricings.TryGetValue(occupation.Id, out var pricing))
                {
                    await context.OccupationPricings.AddAsync(Pricing(occupation, seeder, now, checks));
                    continue;
                }

                var existingCheckTypes = pricing.VerificationChecks.Select(c => c.CheckType).ToHashSet();
                foreach (var missingCheck in checks.Where(c => !existingCheckTypes.Contains(c.CheckType)))
                {
                    pricing.VerificationChecks.Add(missingCheck);
                }
            }

            await context.SaveChangesAsync();
        }

        private static OccupationPricingEntity Pricing(
            OccupationEntity occupation,
            string user,
            DateTime now,
            IEnumerable<OccupationVerificationCheckConfigEntity> checks) =>
            new()
            {
                Occupation = occupation,
                ActivationFee = 99m,
                ProfileUnlockFee = 149m,
                MonthlySubscriptionFee = 299m,
                CreatedUser = user,
                CreatedDate = now,
                IsActive = true,
                VerificationChecks = checks.ToList(),
            };

        private static IEnumerable<OccupationVerificationCheckConfigEntity> Standard() =>
        [
            Check(VerificationCheckType.Identity, "Identity Verification", 45m, true, 1),
            Check(VerificationCheckType.CriminalCheck, "Criminal Record Check", 95m, true, 2),
        ];

        private static IEnumerable<OccupationVerificationCheckConfigEntity> Transport() =>
        [
            .. Standard(),
            Check(VerificationCheckType.VehicleLookup, "Vehicle Registration Check", 55m, true, 3),
        ];

        private static IEnumerable<OccupationVerificationCheckConfigEntity> Technical() =>
        [
            .. Standard(),
            Check(VerificationCheckType.QualificationCheck, "Qualification Verification", 75m, true, 3),
        ];

        private static IEnumerable<OccupationVerificationCheckConfigEntity> Logistics() =>
        [
            .. Standard(),
            Check(VerificationCheckType.QualificationCheck, "Forklift Operator Certificate Verification", 75m, true, 3),
        ];

        private static IEnumerable<OccupationVerificationCheckConfigEntity> Care() =>
        [
            .. Standard(),
            Check(VerificationCheckType.FaceMatch, "Biometric Face Match", 65m, true, 3),
        ];

        private static IEnumerable<OccupationVerificationCheckConfigEntity> PersonalCare() =>
        [
            .. Standard(),
            Check(VerificationCheckType.QualificationCheck, "Trade or Skills Certificate Verification", 75m, false, 3),
        ];

        private static IEnumerable<OccupationVerificationCheckConfigEntity> Supervisory() =>
        [
            .. Standard(),
            Check(VerificationCheckType.QualificationCheck, "Management / Hospitality Qualification Verification", 75m, false, 3),
        ];

        private static OccupationVerificationCheckConfigEntity Check(
            VerificationCheckType type,
            string label,
            decimal price,
            bool required,
            int order) =>
            new()
            {
                CheckType = type,
                DisplayLabel = label,
                Price = price,
                IsRequired = required,
                DisplayOrder = order,
                CreatedUser = "Vettly",
                CreatedDate = DateTime.UtcNow,
                IsActive = true,
            };
    }
}
