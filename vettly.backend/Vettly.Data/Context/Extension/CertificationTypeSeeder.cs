// <copyright file="CertificationTypeSeeder.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Data.Context.Extension
{
    using Microsoft.EntityFrameworkCore;
    using Vettly.Entities;

    internal static class CertificationTypeSeeder
    {
        public static async Task SeedAsync(VettlyContext context)
        {
            var techCategory = await context.OccupationCategories
                .FirstOrDefaultAsync(c => c.Code == "X9M4Q");
            var logisticsCategory = await context.OccupationCategories
                .FirstOrDefaultAsync(c => c.Code == "L4W7D");
            var transportCategory = await context.OccupationCategories
                .FirstOrDefaultAsync(c => c.Code == "A7K2P");
            var careCategory = await context.OccupationCategories
                .FirstOrDefaultAsync(c => c.Code == "C2S9P");
            var hospitalityCategory = await context.OccupationCategories
                .FirstOrDefaultAsync(c => c.Code == "H1T6Y");
            var personalCareCategory = await context.OccupationCategories
                .FirstOrDefaultAsync(c => c.Code == "P6C4R");

            var electrician = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "E2L5C");
            var plumber = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "P9L6B");
            var mechanic = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "M3C7H");
            var technician = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "T8N4K");
            var forkliftOperator = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "F7L9O");
            var childCaregiver = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "C6C3G");
            var barista = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "B3R5A");
            var bartender = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "B4T9D");
            var kitchenAssistant = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "K5T2A");
            var cook = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "C6K8W");
            var cateringAssistant = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "C7G3A");
            var restaurantSupervisor = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "R8S6V");
            var auPair = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "A5P8R");
            var babysitter = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "B6S9T");
            var ecdPractitioner = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "E7D3P");
            var barber = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "B7R2B");
            var hairStylist = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "H5S8T");
            var makeupArtist = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "M4U2A");

            var now = DateTime.UtcNow;
            const string seeder = "Vettly";
            const string pdfJpeg = "application/pdf,image/jpeg,image/png";

            var certTypes = new List<CertificationTypeEntity>
            {
                // Technical — Electrician
                new() { Code = "wireman-license", Name = "Wireman's License", Description = "Issued by the Department of Employment and Labour.", OccupationCategoryId = techCategory?.Id, OccupationId = electrician?.Id, IsMandatory = true, IsRecommended = false, RequiresExpiryDate = false, RequiresCertificateNumber = true, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 20, DisplayOrder = 1, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "master-installation-electrician", Name = "Master Installation Electrician", Description = "Registration as a qualified installation electrician.", OccupationCategoryId = techCategory?.Id, OccupationId = electrician?.Id, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = false, RequiresCertificateNumber = true, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 15, DisplayOrder = 2, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "coc-certificate", Name = "Certificate of Compliance (COC)", Description = "Certificate of compliance for completed electrical installation work.", OccupationCategoryId = techCategory?.Id, OccupationId = electrician?.Id, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = true, RequiresCertificateNumber = true, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 10, DisplayOrder = 3, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "ecsa-registration", Name = "ECSA Registration", Description = "Engineering Council of South Africa professional registration.", OccupationCategoryId = techCategory?.Id, OccupationId = electrician?.Id, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = true, RequiresCertificateNumber = true, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 10, DisplayOrder = 4, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "electrical-trade-test", Name = "Electrical Trade Test Certificate", Description = "Trade test certificate for electrical artisans.", OccupationCategoryId = techCategory?.Id, OccupationId = electrician?.Id, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = false, RequiresCertificateNumber = true, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 35, DisplayOrder = 5, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "solar-certification", Name = "Solar / PV Certification", Description = "Certification for photovoltaic (solar) installations.", OccupationCategoryId = techCategory?.Id, OccupationId = electrician?.Id, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = false, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 10, DisplayOrder = 6, CreatedUser = seeder, CreatedDate = now, IsActive = true },

                // Technical — Plumber
                new() { Code = "pirb-registration", Name = "PIRB Registration", Description = "Plumbing Industry Registration Board registration.", OccupationCategoryId = techCategory?.Id, OccupationId = plumber?.Id, IsMandatory = true, IsRecommended = false, RequiresExpiryDate = true, RequiresCertificateNumber = true, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 20, DisplayOrder = 1, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "plumbing-trade-cert", Name = "Plumbing Trade Certificate", Description = "Trade qualification issued after completing a plumbing apprenticeship.", OccupationCategoryId = techCategory?.Id, OccupationId = plumber?.Id, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = false, RequiresCertificateNumber = true, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 15, DisplayOrder = 2, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "plumbing-compliance-cert", Name = "Compliance Certificate", Description = "Certificate of compliance for completed plumbing work.", OccupationCategoryId = techCategory?.Id, OccupationId = plumber?.Id, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = true, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 15, DisplayOrder = 3, CreatedUser = seeder, CreatedDate = now, IsActive = true },

                // Technical — Mechanic
                new() { Code = "artisan-recognition-award", Name = "Artisan Recognition of Prior Learning (ARPL)", Description = "Recognition of prior learning for experienced artisans without formal trade qualifications.", OccupationCategoryId = techCategory?.Id, OccupationId = mechanic?.Id, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = false, RequiresCertificateNumber = true, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 15, DisplayOrder = 1, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "merseta-trade-test", Name = "MERSETA Trade Test Certificate", Description = "Artisan trade test for motor mechanics.", OccupationCategoryId = techCategory?.Id, OccupationId = mechanic?.Id, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = false, RequiresCertificateNumber = true, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 15, DisplayOrder = 2, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "oem-certification", Name = "OEM / Manufacturer Certification", Description = "Brand-specific certification (e.g. BMW, Mercedes, Toyota).", OccupationCategoryId = techCategory?.Id, OccupationId = mechanic?.Id, IsMandatory = false, IsRecommended = false, RequiresExpiryDate = true, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 10, DisplayOrder = 3, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "diesel-specialist", Name = "Diesel Specialist Certificate", Description = "Specialist qualification for diesel engine systems.", OccupationCategoryId = techCategory?.Id, OccupationId = mechanic?.Id, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = false, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 20, DisplayOrder = 4, CreatedUser = seeder, CreatedDate = now, IsActive = true },

                // Technical — Technician
                new() { Code = "technical-n-diploma", Name = "Technical N Diploma", Description = "National technical (N-level) diploma qualification.", OccupationCategoryId = techCategory?.Id, OccupationId = technician?.Id, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = false, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 15, DisplayOrder = 1, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "occupational-health-safety", Name = "Occupational Health & Safety Certificate", Description = "Certification in workplace health and safety practices.", OccupationCategoryId = techCategory?.Id, OccupationId = technician?.Id, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = true, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 10, DisplayOrder = 2, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "product-training-cert", Name = "Product / Brand Training Certificate", Description = "Brand or product-specific technical training certificate.", OccupationCategoryId = techCategory?.Id, OccupationId = technician?.Id, IsMandatory = false, IsRecommended = false, RequiresExpiryDate = true, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 5, DisplayOrder = 3, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "hvac-certification", Name = "HVAC Certification", Description = "Qualification for heating, ventilation, and air conditioning systems.", OccupationCategoryId = techCategory?.Id, OccupationId = technician?.Id, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = false, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 30, DisplayOrder = 4, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "comptia-cert", Name = "CompTIA / IT Certification", Description = "CompTIA A+, Network+, Security+ or equivalent.", OccupationCategoryId = techCategory?.Id, OccupationId = technician?.Id, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = false, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 25, DisplayOrder = 5, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "telecoms-certification", Name = "Telecoms / Fibre Certification", Description = "Certification for fibre optic or telecoms installation.", OccupationCategoryId = techCategory?.Id, OccupationId = technician?.Id, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = false, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 25, DisplayOrder = 6, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "cctv-security-cert", Name = "CCTV / Security Systems Certificate", Description = "Certification for CCTV installation and security systems.", OccupationCategoryId = techCategory?.Id, OccupationId = technician?.Id, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = false, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 20, DisplayOrder = 7, CreatedUser = seeder, CreatedDate = now, IsActive = true },

                // Logistics — Forklift Operator
                new() { Code = "forklift-cert", Name = "Forklift Operator Certificate", OccupationCategoryId = logisticsCategory?.Id, OccupationId = forkliftOperator?.Id, IsMandatory = true, IsRecommended = false, RequiresExpiryDate = true, RequiresCertificateNumber = true, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 20, DisplayOrder = 1, CreatedUser = seeder, CreatedDate = now, IsActive = true },

                // Care & Support — Child Caregiver
                new() { Code = "childcare-ecd-cert", Name = "Childcare / ECD Certificate", Description = "Early childhood development or childcare training certificate.", OccupationCategoryId = careCategory?.Id, OccupationId = childCaregiver?.Id, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = false, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 20, DisplayOrder = 1, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "paediatric-first-aid-cert", Name = "Paediatric First Aid Certificate", Description = "First aid certificate focused on infants and children.", OccupationCategoryId = careCategory?.Id, OccupationId = childCaregiver?.Id, IsMandatory = true, IsRecommended = false, RequiresExpiryDate = true, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 20, DisplayOrder = 2, CreatedUser = seeder, CreatedDate = now, IsActive = true },

                // Personal Care
                new() { Code = "barbering-cert", Name = "Barbering Certificate", Description = "Formal barbering, grooming, or men's hair cutting training certificate.", OccupationCategoryId = personalCareCategory?.Id, OccupationId = barber?.Id, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = false, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 20, DisplayOrder = 1, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "hairdressing-cosmetology-cert", Name = "Hairdressing / Cosmetology Certificate", Description = "Hair styling, cosmetology, or salon services training certificate.", OccupationCategoryId = personalCareCategory?.Id, OccupationId = hairStylist?.Id, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = false, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 20, DisplayOrder = 1, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "salon-hygiene-cert", Name = "Salon Hygiene Certificate", Description = "Training in safe, hygienic salon/barber practices and tool sanitation.", OccupationCategoryId = personalCareCategory?.Id, OccupationId = null, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = true, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 10, DisplayOrder = 2, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "hair-coloring-chemical-cert", Name = "Hair Colouring / Chemical Services Certificate", Description = "Training for colour, highlights, chemical treatments, and safe product handling.", OccupationCategoryId = personalCareCategory?.Id, OccupationId = hairStylist?.Id, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = false, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 15, DisplayOrder = 3, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "advanced-fade-techniques", Name = "Advanced Fade Techniques Certificate", Description = "Training for advanced fade, skin fade, straight razor, and precision barbering techniques.", OccupationCategoryId = personalCareCategory?.Id, OccupationId = barber?.Id, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = false, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 15, DisplayOrder = 4, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "bridal-makeup-certification", Name = "Bridal Makeup Certification", Description = "Training in bridal makeup application, event preparation, and long-wear makeup techniques.", OccupationCategoryId = personalCareCategory?.Id, OccupationId = makeupArtist?.Id, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = false, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 15, DisplayOrder = 5, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "airbrush-makeup-training", Name = "Airbrush Makeup Training", Description = "Training in airbrush makeup tools, hygiene, application, and finish techniques.", OccupationCategoryId = personalCareCategory?.Id, OccupationId = makeupArtist?.Id, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = false, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 15, DisplayOrder = 6, CreatedUser = seeder, CreatedDate = now, IsActive = true },

                // Hospitality — Barista
                new() { Code = "barista-training-cert", Name = "Barista Training Certificate", Description = "Formal barista training from an accredited coffee school or specialty coffee provider.", OccupationCategoryId = hospitalityCategory?.Id, OccupationId = barista?.Id, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = false, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 30, DisplayOrder = 1, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "sca-certificate", Name = "SCA (Specialty Coffee Association) Certificate", Description = "Internationally recognised Specialty Coffee Association barista or brewing certification.", OccupationCategoryId = hospitalityCategory?.Id, OccupationId = barista?.Id, IsMandatory = false, IsRecommended = false, RequiresExpiryDate = false, RequiresCertificateNumber = true, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 25, DisplayOrder = 2, CreatedUser = seeder, CreatedDate = now, IsActive = true },

                // Hospitality — Bartender
                new() { Code = "bartending-certificate", Name = "Bartending Certificate", Description = "Formal bartending qualification from an accredited bartending school or institution.", OccupationCategoryId = hospitalityCategory?.Id, OccupationId = bartender?.Id, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = false, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 30, DisplayOrder = 1, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "responsible-alcohol-service-cert", Name = "Responsible Alcohol Service Certificate", Description = "Training in responsible alcohol service and compliance with the South African Liquor Act.", OccupationCategoryId = hospitalityCategory?.Id, OccupationId = bartender?.Id, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = false, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 20, DisplayOrder = 2, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "liquor-law-cert", Name = "Liquor Law / Compliance Certificate", Description = "Awareness training on South African liquor legislation and responsible service obligations.", OccupationCategoryId = hospitalityCategory?.Id, OccupationId = bartender?.Id, IsMandatory = false, IsRecommended = false, RequiresExpiryDate = false, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 15, DisplayOrder = 3, CreatedUser = seeder, CreatedDate = now, IsActive = true },

                // Hospitality — Kitchen Assistant
                new() { Code = "food-handling-cert", Name = "Food Handling Certificate", Description = "Certificate in safe food handling practices for kitchen staff.", OccupationCategoryId = hospitalityCategory?.Id, OccupationId = kitchenAssistant?.Id, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = true, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 20, DisplayOrder = 1, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "ohs-kitchen-cert", Name = "Occupational Health & Safety Certificate (Kitchen)", Description = "OHS training specific to commercial kitchen environments and food safety compliance.", OccupationCategoryId = hospitalityCategory?.Id, OccupationId = kitchenAssistant?.Id, IsMandatory = false, IsRecommended = false, RequiresExpiryDate = false, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 10, DisplayOrder = 2, CreatedUser = seeder, CreatedDate = now, IsActive = true },

                // Hospitality — Cook
                new() { Code = "hospitality-cookery-cert", Name = "Hospitality / Cookery Certificate", Description = "Formal qualification in cookery or culinary arts from an accredited training institution.", OccupationCategoryId = hospitalityCategory?.Id, OccupationId = cook?.Id, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = false, RequiresCertificateNumber = true, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 30, DisplayOrder = 1, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "haccp-training-cert", Name = "HACCP Training Certificate", Description = "Hazard Analysis and Critical Control Points (HACCP) food safety management training.", OccupationCategoryId = hospitalityCategory?.Id, OccupationId = cook?.Id, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = false, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 20, DisplayOrder = 2, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "food-allergen-training", Name = "Food Allergen Awareness Certificate", Description = "Training in identifying, labelling, and managing food allergens in a kitchen environment.", OccupationCategoryId = hospitalityCategory?.Id, OccupationId = cook?.Id, IsMandatory = false, IsRecommended = false, RequiresExpiryDate = false, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 10, DisplayOrder = 3, CreatedUser = seeder, CreatedDate = now, IsActive = true },

                // Hospitality — Catering Assistant
                new() { Code = "catering-hospitality-cert", Name = "Hospitality / Catering Certificate", Description = "Short-course or full qualification in hospitality or catering services.", OccupationCategoryId = hospitalityCategory?.Id, OccupationId = cateringAssistant?.Id, IsMandatory = false, IsRecommended = false, RequiresExpiryDate = false, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 20, DisplayOrder = 1, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "event-catering-cert", Name = "Event Catering Certificate", Description = "Training in event or off-site catering operations, service standards, and logistics.", OccupationCategoryId = hospitalityCategory?.Id, OccupationId = cateringAssistant?.Id, IsMandatory = false, IsRecommended = false, RequiresExpiryDate = false, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 15, DisplayOrder = 2, CreatedUser = seeder, CreatedDate = now, IsActive = true },

                // Hospitality — Restaurant Supervisor
                new() { Code = "restaurant-supervisor-cert", Name = "Supervisory Management Certificate", Description = "Qualification in supervisory or team management from an accredited business or hospitality provider.", OccupationCategoryId = hospitalityCategory?.Id, OccupationId = restaurantSupervisor?.Id, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = false, RequiresCertificateNumber = true, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 25, DisplayOrder = 1, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "hospitality-management-cert", Name = "Hospitality Management Certificate / Diploma", Description = "Formal hospitality management qualification from an accredited institution.", OccupationCategoryId = hospitalityCategory?.Id, OccupationId = restaurantSupervisor?.Id, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = false, RequiresCertificateNumber = true, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 25, DisplayOrder = 2, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "liquor-law-cert-supervisor", Name = "Liquor Law Compliance Certificate (Supervisor)", Description = "Supervisory-level training in the South African Liquor Act and responsible alcohol service.", OccupationCategoryId = hospitalityCategory?.Id, OccupationId = restaurantSupervisor?.Id, IsMandatory = false, IsRecommended = false, RequiresExpiryDate = false, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 15, DisplayOrder = 3, CreatedUser = seeder, CreatedDate = now, IsActive = true },

                // Care & Support — Au Pair
                new() { Code = "au-pair-childcare-cert", Name = "Au Pair / Childcare Certificate", Description = "Formal au pair or childcare qualification from an accredited provider.", OccupationCategoryId = careCategory?.Id, OccupationId = auPair?.Id, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = false, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 25, DisplayOrder = 1, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "au-pair-first-aid-cert", Name = "First Aid Certificate (Au Pair)", Description = "Valid first aid certificate relevant to childcare environments.", OccupationCategoryId = careCategory?.Id, OccupationId = auPair?.Id, IsMandatory = true, IsRecommended = false, RequiresExpiryDate = true, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 20, DisplayOrder = 2, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "au-pair-paediatric-first-aid", Name = "Paediatric First Aid Certificate", Description = "First aid certificate with a paediatric (child-focused) module.", OccupationCategoryId = careCategory?.Id, OccupationId = auPair?.Id, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = true, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 20, DisplayOrder = 3, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "au-pair-child-protection", Name = "Child Protection Training Certificate", Description = "Training in recognising and reporting child abuse and neglect.", OccupationCategoryId = careCategory?.Id, OccupationId = auPair?.Id, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = false, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 15, DisplayOrder = 4, CreatedUser = seeder, CreatedDate = now, IsActive = true },

                // Care & Support — Babysitter
                new() { Code = "babysitter-first-aid-cert", Name = "First Aid Certificate (Babysitter)", Description = "Valid first aid certificate for childcare.", OccupationCategoryId = careCategory?.Id, OccupationId = babysitter?.Id, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = true, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 20, DisplayOrder = 1, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "babysitter-paediatric-first-aid", Name = "Paediatric First Aid Certificate", Description = "First aid with a paediatric module for infant and child emergencies.", OccupationCategoryId = careCategory?.Id, OccupationId = babysitter?.Id, IsMandatory = false, IsRecommended = false, RequiresExpiryDate = true, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 15, DisplayOrder = 2, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "babysitter-childcare-cert", Name = "Childcare / Babysitting Certificate", Description = "Formal short-course or certificate in childcare or babysitting.", OccupationCategoryId = careCategory?.Id, OccupationId = babysitter?.Id, IsMandatory = false, IsRecommended = false, RequiresExpiryDate = false, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 20, DisplayOrder = 3, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "babysitter-child-protection", Name = "Child Protection Training", Description = "Training in identifying signs of abuse and reporting obligations.", OccupationCategoryId = careCategory?.Id, OccupationId = babysitter?.Id, IsMandatory = false, IsRecommended = false, RequiresExpiryDate = false, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 10, DisplayOrder = 4, CreatedUser = seeder, CreatedDate = now, IsActive = true },

                // Care & Support — ECD Practitioner
                new() { Code = "ecd-level-4-cert", Name = "ECD Level 4 / NQF4 Certificate", Description = "National Certificate in Early Childhood Development (NQF Level 4), the core SA qualification for ECD practitioners.", OccupationCategoryId = careCategory?.Id, OccupationId = ecdPractitioner?.Id, IsMandatory = true, IsRecommended = false, RequiresExpiryDate = false, RequiresCertificateNumber = true, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 30, DisplayOrder = 1, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "ecd-level-5-cert", Name = "ECD Level 5 / Higher Certificate", Description = "Higher Certificate or Diploma in ECD (NQF Level 5 or above).", OccupationCategoryId = careCategory?.Id, OccupationId = ecdPractitioner?.Id, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = false, RequiresCertificateNumber = true, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 20, DisplayOrder = 2, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "ecd-first-aid-cert", Name = "First Aid Certificate (ECD)", Description = "Valid first aid certificate, required for ECD centre registration in South Africa.", OccupationCategoryId = careCategory?.Id, OccupationId = ecdPractitioner?.Id, IsMandatory = true, IsRecommended = false, RequiresExpiryDate = true, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 15, DisplayOrder = 3, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "ecd-paediatric-first-aid", Name = "Paediatric First Aid Certificate", Description = "First aid certificate with specific infant and child CPR / emergency modules.", OccupationCategoryId = careCategory?.Id, OccupationId = ecdPractitioner?.Id, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = true, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 15, DisplayOrder = 4, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "ecd-child-protection-cert", Name = "Child Protection Training Certificate", Description = "Mandatory training in child protection, abuse recognition, and reporting under the Children's Act.", OccupationCategoryId = careCategory?.Id, OccupationId = ecdPractitioner?.Id, IsMandatory = true, IsRecommended = false, RequiresExpiryDate = false, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 15, DisplayOrder = 5, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "sace-registration", Name = "SACE Registration", Description = "South African Council for Educators registration, required for Grade R practitioners.", OccupationCategoryId = careCategory?.Id, OccupationId = ecdPractitioner?.Id, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = true, RequiresCertificateNumber = true, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 10, DisplayOrder = 6, CreatedUser = seeder, CreatedDate = now, IsActive = true },

                // Cross-category certs
                new() { Code = "food-safety-cert", Name = "Food Safety Certificate", OccupationCategoryId = null, OccupationId = null, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = true, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 10, DisplayOrder = 10, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "first-aid-cert", Name = "First Aid Certificate", OccupationCategoryId = null, OccupationId = null, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = true, RequiresCertificateNumber = false, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 10, DisplayOrder = 11, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "pdp", Name = "Professional Driving Permit (PDP)", OccupationCategoryId = transportCategory?.Id, OccupationId = null, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = true, RequiresCertificateNumber = true, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 15, DisplayOrder = 1, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "drivers-license-code-8", Name = "Driver's License Code 8", OccupationCategoryId = transportCategory?.Id, OccupationId = null, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = true, RequiresCertificateNumber = true, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 20, DisplayOrder = 2, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "drivers-license-code-10", Name = "Driver's License Code 10", OccupationCategoryId = transportCategory?.Id, OccupationId = null, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = true, RequiresCertificateNumber = true, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 15, DisplayOrder = 3, CreatedUser = seeder, CreatedDate = now, IsActive = true },
                new() { Code = "drivers-license-code-14", Name = "Driver's License Code 14", OccupationCategoryId = transportCategory?.Id, OccupationId = null, IsMandatory = false, IsRecommended = true, RequiresExpiryDate = true, RequiresCertificateNumber = true, AcceptedFileTypes = pdfJpeg, TrustWeightPercent = 15, DisplayOrder = 4, CreatedUser = seeder, CreatedDate = now, IsActive = true },
            };

            var existingCertTypes = await context.CertificationTypes.ToListAsync();
            var existingByCode = existingCertTypes.ToDictionary(
                certificationType => certificationType.Code,
                StringComparer.OrdinalIgnoreCase);
            var hasChanges = false;

            foreach (var certType in certTypes)
            {
                if (existingByCode.TryGetValue(certType.Code, out var existing))
                {
                    existing.Name = certType.Name;
                    existing.Description = certType.Description;
                    existing.OccupationCategoryId = certType.OccupationCategoryId;
                    existing.OccupationId = certType.OccupationId;
                    existing.IsMandatory = certType.IsMandatory;
                    existing.IsRecommended = certType.IsRecommended;
                    existing.RequiresExpiryDate = certType.RequiresExpiryDate;
                    existing.RequiresCertificateNumber = certType.RequiresCertificateNumber;
                    existing.AcceptedFileTypes = certType.AcceptedFileTypes;
                    existing.TrustWeightPercent = certType.TrustWeightPercent;
                    existing.DisplayOrder = certType.DisplayOrder;
                    existing.IsActive = true;
                    existing.UpdatedUser = seeder;
                    existing.UpdatedDate = now;
                    hasChanges = true;
                    continue;
                }

                await context.CertificationTypes.AddAsync(certType);
                hasChanges = true;
            }

            if (hasChanges)
            {
                await context.SaveChangesAsync();
            }
        }
    }
}
