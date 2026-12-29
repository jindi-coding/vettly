// <copyright file="PersonalCareOccupationSeedTests.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Test.Occupations
{
    /// <summary>Covers seeding of the Personal Care occupation category and its Barber, Hair Stylist, and Child Caregiver occupations across pricing, requirements, certifications, and frontend capability config.</summary>
    public class PersonalCareOccupationSeedTests
    {
        /// <summary>Verifies that the occupation category and occupation seeders include Personal Care and Child Caregiver entries.</summary>
        [Fact]
        public void OccupationSeeders_IncludePersonalCareAndChildCaregiver()
        {
            var categories = File.ReadAllText(GetRepoPath("Vettly.Data", "Context", "Extension", "OccupationCategorySeeder.cs"));
            var occupations = File.ReadAllText(GetRepoPath("Vettly.Data", "Context", "Extension", "OccupationSeeder.cs"));

            Assert.Contains("Name = \"Personal Care\"", categories);
            Assert.Contains("Code = \"P6C4R\"", categories);
            Assert.Contains("Name = \"Barber\"", occupations);
            Assert.Contains("Name = \"Hair Stylist\"", occupations);
            Assert.Contains("Name = \"Child Caregiver\"", occupations);
        }

        /// <summary>Verifies that the occupation pricing seeder maps the new occupations to their verification check groups.</summary>
        [Fact]
        public void OccupationPricingSeeder_MapsNewOccupationsToVerificationChecks()
        {
            var pricing = File.ReadAllText(GetRepoPath("Vettly.Data", "Context", "Extension", "OccupationPricingSeeder.cs"));

            Assert.Contains("[\"B7R2B\"] = PersonalCare", pricing);
            Assert.Contains("[\"H5S8T\"] = PersonalCare", pricing);
            Assert.Contains("[\"C6C3G\"] = Care", pricing);
            Assert.Contains("Trade or Skills Certificate Verification", pricing);
        }

        /// <summary>Verifies that the occupation requirement and certification type seeders map the new occupations' required certificates, and are not gated behind an existing-data guard.</summary>
        [Fact]
        public void RequirementAndCertificationSeeders_MapNewOccupationCertificates()
        {
            var requirements = File.ReadAllText(GetRepoPath("Vettly.Data", "Context", "Extension", "OccupationRequirementSeeder.cs"));
            var certifications = File.ReadAllText(GetRepoPath("Vettly.Data", "Context", "Extension", "CertificationTypeSeeder.cs"));

            Assert.Contains("personal-care-capability-profile", requirements);
            Assert.Contains("barber-trade-cert", requirements);
            Assert.Contains("hair-stylist-trade-cert", requirements);
            Assert.Contains("child-caregiver-childcare-cert", requirements);
            Assert.Contains("child-caregiver-pediatric-first-aid", requirements);
            Assert.Contains("barbering-cert", certifications);
            Assert.Contains("hairdressing-cosmetology-cert", certifications);
            Assert.Contains("childcare-ecd-cert", certifications);
            Assert.Contains("paediatric-first-aid-cert", certifications);
            Assert.DoesNotContain("if (await context.CertificationTypes.AnyAsync())", certifications);
            Assert.DoesNotContain("if (await context.OccupationVerificationRequirements.AnyAsync())", requirements);
        }

        /// <summary>Verifies that the frontend general capability config includes capability fields for Child Caregiver, Barber, and Hair Stylist occupations.</summary>
        [Fact]
        public void CapabilityConfig_IncludesPersonalCareAndChildCaregiverOccupations()
        {
            var capabilityConfig = File.ReadAllText(GetRepoPath("..", "vettly-frontend", "src", "features", "workers", "config", "generalCapabilityConfig.ts"));

            Assert.Contains("\"Child Caregiver\": [", capabilityConfig);
            Assert.Contains("paediatricFirstAidTrained", capabilityConfig);
            Assert.Contains("Barber: [", capabilityConfig);
            Assert.Contains("beardTrimming", capabilityConfig);
            Assert.Contains("\"Hair Stylist\": [", capabilityConfig);
            Assert.Contains("chemicalTreatments", capabilityConfig);
        }

        private static string GetRepoPath(params string[] parts)
        {
            return Path.GetFullPath(Path.Combine(new[] { AppContext.BaseDirectory, "..", "..", "..", ".." }.Concat(parts).ToArray()));
        }
    }
}
