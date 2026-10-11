// <copyright file="OccupationCapabilityFieldSeeder.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Data.Context.Extension
{
    using System.Text.Json;
    using Microsoft.EntityFrameworkCore;
    using Vettly.Entities;

    /// <summary>
    /// Seeds OccupationCapabilityField rows for every general occupation.
    /// Technical occupations (Electrician, Plumber, Mechanic, Technician) use strongly-typed
    /// capability profiles and are excluded here — they have their own form flow.
    /// </summary>
    internal static class OccupationCapabilityFieldSeeder
    {
        public static async Task SeedAsync(VettlyContext context)
        {
            // ── Category lookups ─────────────────────────────────────────────────
            var transport = await context.OccupationCategories.FirstOrDefaultAsync(c => c.Code == "A7K2P");
            var domestic = await context.OccupationCategories.FirstOrDefaultAsync(c => c.Code == "B3Z8L");
            var logistics = await context.OccupationCategories.FirstOrDefaultAsync(c => c.Code == "L4W7D");
            var care = await context.OccupationCategories.FirstOrDefaultAsync(c => c.Code == "C2S9P");
            var hospitality = await context.OccupationCategories.FirstOrDefaultAsync(c => c.Code == "H1T6Y");
            var personalCare = await context.OccupationCategories.FirstOrDefaultAsync(c => c.Code == "P6C4R");

            // ── Occupation lookups ────────────────────────────────────────────────
            var eHailing = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "J5N0C");
            var courier = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "K8L3M");
            var truck = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "T4R7D");
            var taxi = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "X1T9D");
            var cleaner = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "D4C7L");
            var gardener = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "G8R2M");
            var caretaker = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "C1T5K");
            var warehouse = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "W2H4R");
            var forklift = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "F7L9O");
            var caregiver = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "C4R7G");
            var childcareWorker = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "C9H2W");
            var childCaregiver = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "C6C3G");
            var auPair = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "A5P8R");
            var babysitter = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "B6S9T");
            var ecdPractitioner = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "E7D3P");
            var waiter = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "W8T3R");
            var chef = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "C2H6F");
            var barista = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "B3R5A");
            var bartender = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "B4T9D");
            var kitchenAssistant = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "K5T2A");
            var cook = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "C6K8W");
            var cateringAssistant = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "C7G3A");
            var restaurantSupervisor = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "R8S6V");
            var barber = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "B7R2B");
            var hairStylist = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "H5S8T");
            var makeupArtist = await context.Occupations.FirstOrDefaultAsync(o => o.Code == "M4U2A");

            var now = DateTime.UtcNow;
            const string seeder = "Vettly";

            var forkliftLicenseFields = await context.OccupationCapabilityFields
                .Where(field => field.FieldKey == "forkifliftLicenseValid" || field.FieldKey == "forkliftLicenseValid")
                .ToListAsync();

            foreach (var field in forkliftLicenseFields.Where(field => field.FieldKey == "forkifliftLicenseValid"))
            {
                var canonicalExists = forkliftLicenseFields.Any(candidate =>
                    candidate.Id != field.Id &&
                    candidate.OccupationId == field.OccupationId &&
                    candidate.FieldKey == "forkliftLicenseValid");

                if (canonicalExists)
                {
                    field.IsActive = false;
                }
                else
                {
                    field.FieldKey = "forkliftLicenseValid";
                }

                field.UpdatedUser = seeder;
                field.UpdatedDate = now;
            }

            var legacyForkliftCapabilityProfiles = await context.WorkerCapabilityProfiles
                .Where(profile => profile.OccupationSpecificData != null &&
                    profile.OccupationSpecificData.Contains("\"forkifliftLicenseValid\""))
                .ToListAsync();

            foreach (var profile in legacyForkliftCapabilityProfiles)
            {
                profile.OccupationSpecificData = profile.OccupationSpecificData?.Replace(
                    "\"forkifliftLicenseValid\"",
                    "\"forkliftLicenseValid\"");
                profile.UpdatedUser = seeder;
                profile.UpdatedDate = now;
            }

            if (forkliftLicenseFields.Any(field => field.UpdatedDate == now) ||
                legacyForkliftCapabilityProfiles.Count > 0)
            {
                await context.SaveChangesAsync();
            }

            // ── Existing keys — avoid re-seeding ──────────────────────────────────
            var existingKeys = await context.OccupationCapabilityFields
                .Select(f => new { f.OccupationId, f.FieldKey })
                .ToListAsync();
            var existingSet = existingKeys
                .Select(x => $"{x.OccupationId}:{x.FieldKey}")
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            bool Exists(int? occupationId, string fieldKey) =>
                existingSet.Contains($"{occupationId}:{fieldKey}");

            var fields = new List<OccupationCapabilityFieldEntity>();

            void Add(
                int? catId,
                int? occId,
                string key,
                string label,
                string type,
                string[]? options = null,
                string? group = null,
                int order = 0)
            {
                if (Exists(occId, key))
                {
                    return;
                }

                fields.Add(new OccupationCapabilityFieldEntity
                {
                    OccupationCategoryId = catId,
                    OccupationId = occId,
                    FieldKey = key,
                    Label = label,
                    FieldType = type,
                    Options = options is { Length: > 0 } ? JsonSerializer.Serialize(options) : null,
                    GroupName = group,
                    DisplayOrder = order,
                    CreatedUser = seeder,
                    CreatedDate = now,
                    IsActive = true,
                });
            }

            // ════════════════════════════════════════════════════════════════════
            // TRANSPORT
            // ════════════════════════════════════════════════════════════════════

            // E-hailing Driver (J5N0C)
            Add(transport?.Id, eHailing?.Id, "licenseType", "License type", "select", ["Code 8", "Code 10"], "Licensing", 1);
            Add(transport?.Id, eHailing?.Id, "pdpValid", "PDP (Professional Driving Permit) valid", "checkbox", null, "Licensing", 2);
            Add(transport?.Id, eHailing?.Id, "serviceTypes", "Trip types", "multiselect", ["Passenger Transfer", "Airport Transfers", "Long Distance", "Event & Corporate"], "Services", 3);
            Add(transport?.Id, eHailing?.Id, "ehailingExperience", "E-hailing platform experience (Uber, Bolt, inDrive)", "checkbox", null, "Experience", 4);
            Add(transport?.Id, eHailing?.Id, "airportTransfers", "Airport transfers experience", "checkbox", null, "Experience", 5);
            Add(transport?.Id, eHailing?.Id, "longDistanceExperience", "Long-distance experience", "checkbox", null, "Experience", 6);
            Add(transport?.Id, eHailing?.Id, "nightShiftAvailable", "Night shift available", "checkbox", null, "Availability", 7);
            Add(transport?.Id, eHailing?.Id, "vehicleOwner", "Own vehicle", "checkbox", null, "Equipment", 8);
            Add(transport?.Id, eHailing?.Id, "yearsExperience", "Years driving experience", "number", null, null, 9);

            // Courier Driver (K8L3M)
            Add(transport?.Id, courier?.Id, "licenseType", "License type", "select", ["Code 8", "Code 10"], "Licensing", 1);
            Add(transport?.Id, courier?.Id, "pdpValid", "PDP valid", "checkbox", null, "Licensing", 2);
            Add(transport?.Id, courier?.Id, "motorcycleDelivery", "Motorcycle delivery", "checkbox", null, "Services", 3);
            Add(transport?.Id, courier?.Id, "vehicleDelivery", "Vehicle delivery", "checkbox", null, "Services", 4);
            Add(transport?.Id, courier?.Id, "localDelivery", "Local area delivery", "checkbox", null, "Services", 5);
            Add(transport?.Id, courier?.Id, "interProvincialDelivery", "Inter-provincial delivery", "checkbox", null, "Services", 6);
            Add(transport?.Id, courier?.Id, "temperatureSensitiveGoods", "Temperature-sensitive goods", "checkbox", null, "Services", 7);
            Add(transport?.Id, courier?.Id, "fragileGoods", "Fragile / high-value goods", "checkbox", null, "Services", 8);
            Add(transport?.Id, courier?.Id, "yearsExperience", "Years courier experience", "number", null, null, 9);

            // Truck Driver (T4R7D)
            Add(transport?.Id, truck?.Id, "licenseType", "License type", "select", ["Code 10", "Code 14"], "Licensing", 1);
            Add(transport?.Id, truck?.Id, "pdpValid", "PDP valid", "checkbox", null, "Licensing", 2);
            Add(transport?.Id, truck?.Id, "longDistanceExperience", "Long-distance experience", "checkbox", null, "Experience", 3);
            Add(transport?.Id, truck?.Id, "crossBorderExperience", "Cross-border / international experience", "checkbox", null, "Experience", 4);
            Add(transport?.Id, truck?.Id, "hazmatExperience", "Hazmat / dangerous goods experience", "checkbox", null, "Experience", 5);
            Add(transport?.Id, truck?.Id, "reefer", "Refrigerated / reefer trailer", "checkbox", null, "Experience", 6);
            Add(transport?.Id, truck?.Id, "tankerExperience", "Tanker experience", "checkbox", null, "Experience", 7);
            Add(transport?.Id, truck?.Id, "flatbedExperience", "Flatbed / lowbed experience", "checkbox", null, "Experience", 8);
            Add(transport?.Id, truck?.Id, "yearsExperience", "Years truck driving experience", "number", null, null, 9);

            // Taxi Driver (X1T9D)
            Add(transport?.Id, taxi?.Id, "licenseType", "License type", "select", ["Code 10", "Code 14"], "Licensing", 1);
            Add(transport?.Id, taxi?.Id, "pdpValid", "PDP valid", "checkbox", null, "Licensing", 2);
            Add(transport?.Id, taxi?.Id, "vehicleType", "Vehicle type", "select", ["Sedan", "Minibus", "Minibus Taxi (16-seater)", "SUV"], "Vehicle", 3);
            Add(transport?.Id, taxi?.Id, "metered", "Metered taxi experience", "checkbox", null, "Experience", 4);
            Add(transport?.Id, taxi?.Id, "ehailingExperience", "E-hailing experience (Uber, Bolt, inDrive)", "checkbox", null, "Experience", 5);
            Add(transport?.Id, taxi?.Id, "airportTransfers", "Airport transfers experience", "checkbox", null, "Experience", 6);
            Add(transport?.Id, taxi?.Id, "nightShiftAvailable", "Night shift available", "checkbox", null, "Availability", 7);
            Add(transport?.Id, taxi?.Id, "yearsExperience", "Years taxi driving experience", "number", null, null, 8);

            // ════════════════════════════════════════════════════════════════════
            // DOMESTIC SERVICES
            // ════════════════════════════════════════════════════════════════════

            // Cleaner (D4C7L)
            Add(domestic?.Id, cleaner?.Id, "houseCleaning", "House / residential cleaning", "checkbox", null, "Services", 1);
            Add(domestic?.Id, cleaner?.Id, "deepCleaning", "Deep cleaning", "checkbox", null, "Services", 2);
            Add(domestic?.Id, cleaner?.Id, "officeCleaning", "Office / commercial cleaning", "checkbox", null, "Services", 3);
            Add(domestic?.Id, cleaner?.Id, "laundryIroning", "Laundry and ironing", "checkbox", null, "Services", 4);
            Add(domestic?.Id, cleaner?.Id, "airbnbTurnover", "Airbnb / short-term rental turnover", "checkbox", null, "Services", 5);
            Add(domestic?.Id, cleaner?.Id, "carpetCleaning", "Carpet / upholstery cleaning", "checkbox", null, "Services", 6);
            Add(domestic?.Id, cleaner?.Id, "windowCleaning", "Window cleaning", "checkbox", null, "Services", 7);
            Add(domestic?.Id, cleaner?.Id, "ownCleaningSupplies", "Own cleaning supplies", "checkbox", null, "Equipment", 8);
            Add(domestic?.Id, cleaner?.Id, "yearsExperience", "Years cleaning experience", "number", null, null, 9);

            // Gardener (G8R2M)
            Add(domestic?.Id, gardener?.Id, "grassCutting", "Grass cutting / lawn mowing", "checkbox", null, "Services", 1);
            Add(domestic?.Id, gardener?.Id, "treeTrimming", "Tree and hedge trimming", "checkbox", null, "Services", 2);
            Add(domestic?.Id, gardener?.Id, "gardenMaintenance", "General garden maintenance", "checkbox", null, "Services", 3);
            Add(domestic?.Id, gardener?.Id, "wasteRemoval", "Garden waste removal", "checkbox", null, "Services", 4);
            Add(domestic?.Id, gardener?.Id, "irrigation", "Irrigation systems", "checkbox", null, "Services", 5);
            Add(domestic?.Id, gardener?.Id, "landscaping", "Landscaping / garden design", "checkbox", null, "Services", 6);
            Add(domestic?.Id, gardener?.Id, "pestControl", "Pest control", "checkbox", null, "Services", 7);
            Add(domestic?.Id, gardener?.Id, "ownTools", "Own tools / equipment", "checkbox", null, "Equipment", 8);
            Add(domestic?.Id, gardener?.Id, "yearsExperience", "Years gardening experience", "number", null, null, 9);

            // Caretaker (C1T5K)
            Add(domestic?.Id, caretaker?.Id, "propertyCare", "Property care and maintenance", "checkbox", null, "Services", 1);
            Add(domestic?.Id, caretaker?.Id, "cleaningDuties", "Cleaning duties", "checkbox", null, "Services", 2);
            Add(domestic?.Id, caretaker?.Id, "securityDuties", "Basic security duties", "checkbox", null, "Services", 3);
            Add(domestic?.Id, caretaker?.Id, "maintenanceTasks", "Minor maintenance / repairs", "checkbox", null, "Services", 4);
            Add(domestic?.Id, caretaker?.Id, "plumbingBasic", "Basic plumbing", "checkbox", null, "Services", 5);
            Add(domestic?.Id, caretaker?.Id, "electricalBasic", "Basic electrical work", "checkbox", null, "Services", 6);
            Add(domestic?.Id, caretaker?.Id, "liveInAvailable", "Live-in available", "checkbox", null, "Availability", 7);
            Add(domestic?.Id, caretaker?.Id, "yearsExperience", "Years caretaker experience", "number", null, null, 8);

            // ════════════════════════════════════════════════════════════════════
            // LOGISTICS & WAREHOUSE
            // ════════════════════════════════════════════════════════════════════

            // Warehouse Worker (W2H4R)
            Add(logistics?.Id, warehouse?.Id, "heavyLifting", "Heavy lifting (25 kg+)", "checkbox", null, "Physical", 1);
            Add(logistics?.Id, warehouse?.Id, "shiftWork", "Shift work available", "checkbox", null, "Availability", 2);
            Add(logistics?.Id, warehouse?.Id, "pickingPacking", "Picking and packing", "checkbox", null, "Skills", 3);
            Add(logistics?.Id, warehouse?.Id, "stockHandling", "Stock handling / receiving", "checkbox", null, "Skills", 4);
            Add(logistics?.Id, warehouse?.Id, "rfScanning", "RF scanner experience", "checkbox", null, "Skills", 5);
            Add(logistics?.Id, warehouse?.Id, "coldStorage", "Cold storage environment", "checkbox", null, "Skills", 6);
            Add(logistics?.Id, warehouse?.Id, "stockTaking", "Stock-taking / inventory", "checkbox", null, "Skills", 7);
            Add(logistics?.Id, warehouse?.Id, "yearsExperience", "Years warehouse experience", "number", null, null, 8);

            // Forklift Operator (F7L9O)
            Add(logistics?.Id, forklift?.Id, "forkliftLicenseValid", "Forklift license valid", "checkbox", null, "Licensing", 1);
            Add(logistics?.Id, forklift?.Id, "forkliftType", "Forklift type", "multiselect", ["Counterbalance", "Reach", "Order Picker", "Pallet Jack", "Side Loader"], "Equipment", 2);
            Add(logistics?.Id, forklift?.Id, "shiftWork", "Shift work available", "checkbox", null, "Availability", 3);
            Add(logistics?.Id, forklift?.Id, "safetyTraining", "Warehouse safety training completed", "checkbox", null, "Safety", 4);
            Add(logistics?.Id, forklift?.Id, "stockHandling", "Stock handling / receiving", "checkbox", null, "Skills", 5);
            Add(logistics?.Id, forklift?.Id, "yearsExperience", "Years forklift experience", "number", null, null, 6);

            // ════════════════════════════════════════════════════════════════════
            // CARE & SUPPORT
            // ════════════════════════════════════════════════════════════════════

            // Caregiver (C4R7G)
            Add(care?.Id, caregiver?.Id, "elderlyCare", "Elderly care", "checkbox", null, "Care Types", 1);
            Add(care?.Id, caregiver?.Id, "disabilitySupport", "Disability support", "checkbox", null, "Care Types", 2);
            Add(care?.Id, caregiver?.Id, "recoverySupport", "Post-surgery / recovery support", "checkbox", null, "Care Types", 3);
            Add(care?.Id, caregiver?.Id, "dementiaAlzheimersCare", "Dementia / Alzheimer's care", "checkbox", null, "Care Types", 4);
            Add(care?.Id, caregiver?.Id, "palliativeCare", "Palliative / end-of-life care", "checkbox", null, "Care Types", 5);
            Add(care?.Id, caregiver?.Id, "medicationManagement", "Medication management", "checkbox", null, "Skills", 6);
            Add(care?.Id, caregiver?.Id, "liveInAvailable", "Live-in available", "checkbox", null, "Availability", 7);
            Add(care?.Id, caregiver?.Id, "nightShiftAvailable", "Night shift available", "checkbox", null, "Availability", 8);
            Add(care?.Id, caregiver?.Id, "firstAidTrained", "First aid trained", "checkbox", null, "Certifications", 9);
            Add(care?.Id, caregiver?.Id, "yearsExperience", "Years caregiving experience", "number", null, null, 10);

            // Childcare Worker (C9H2W)
            Add(care?.Id, childcareWorker?.Id, "babyToddlerExperience", "Baby / toddler experience (0–2 years)", "checkbox", null, "Age Groups", 1);
            Add(care?.Id, childcareWorker?.Id, "preschoolExperience", "Preschool age (3–5 years)", "checkbox", null, "Age Groups", 2);
            Add(care?.Id, childcareWorker?.Id, "schoolAgeExperience", "School age (6–12 years)", "checkbox", null, "Age Groups", 3);
            Add(care?.Id, childcareWorker?.Id, "specialNeedsExperience", "Special needs / therapy support", "checkbox", null, "Skills", 4);
            Add(care?.Id, childcareWorker?.Id, "schoolPickup", "School pickup and drop-off", "checkbox", null, "Skills", 5);
            Add(care?.Id, childcareWorker?.Id, "homeworkAssistance", "Homework assistance", "checkbox", null, "Skills", 6);
            Add(care?.Id, childcareWorker?.Id, "mealPreparation", "Meal preparation for children", "checkbox", null, "Skills", 7);
            Add(care?.Id, childcareWorker?.Id, "liveInAvailable", "Live-in available", "checkbox", null, "Availability", 8);
            Add(care?.Id, childcareWorker?.Id, "firstAidTrained", "First aid trained", "checkbox", null, "Certifications", 9);
            Add(care?.Id, childcareWorker?.Id, "yearsExperience", "Years childcare experience", "number", null, null, 10);

            // Child Caregiver (C6C3G)
            Add(care?.Id, childCaregiver?.Id, "babyToddlerExperience", "Baby / toddler experience (0–2 years)", "checkbox", null, "Age Groups", 1);
            Add(care?.Id, childCaregiver?.Id, "preschoolExperience", "Preschool age (3–5 years)", "checkbox", null, "Age Groups", 2);
            Add(care?.Id, childCaregiver?.Id, "schoolAgeExperience", "School age (6–12 years)", "checkbox", null, "Age Groups", 3);
            Add(care?.Id, childCaregiver?.Id, "specialNeedsExperience", "Special needs support", "checkbox", null, "Skills", 4);
            Add(care?.Id, childCaregiver?.Id, "schoolPickup", "School pickup and drop-off", "checkbox", null, "Skills", 5);
            Add(care?.Id, childCaregiver?.Id, "homeworkAssistance", "Homework assistance", "checkbox", null, "Skills", 6);
            Add(care?.Id, childCaregiver?.Id, "mealPreparation", "Meal preparation for children", "checkbox", null, "Skills", 7);
            Add(care?.Id, childCaregiver?.Id, "liveInAvailable", "Live-in available", "checkbox", null, "Availability", 8);
            Add(care?.Id, childCaregiver?.Id, "nightShiftAvailable", "Night shift / overnight care", "checkbox", null, "Availability", 9);
            Add(care?.Id, childCaregiver?.Id, "firstAidTrained", "First aid trained", "checkbox", null, "Certifications", 10);
            Add(care?.Id, childCaregiver?.Id, "yearsExperience", "Years child caregiving experience", "number", null, null, 11);

            // Au Pair (A5P8R)
            Add(care?.Id, auPair?.Id, "clientAgeGroups", "Age groups you care for", "multiselect", ["Infant (0–12 months)", "Toddler (1–3 years)", "Preschool (3–5 years)", "School-age (6–12 years)", "Teen (13+)"], "Age Groups", 1);
            Add(care?.Id, auPair?.Id, "infantCare", "Infant care (0–12 months)", "checkbox", null, "Care Skills", 2);
            Add(care?.Id, auPair?.Id, "toddlerCare", "Toddler care (1–3 years)", "checkbox", null, "Care Skills", 3);
            Add(care?.Id, auPair?.Id, "bathingDressing", "Bathing and dressing", "checkbox", null, "Care Skills", 4);
            Add(care?.Id, auPair?.Id, "bedtimeRoutines", "Bedtime routines", "checkbox", null, "Care Skills", 5);
            Add(care?.Id, auPair?.Id, "mealPreparation", "Meal preparation for children", "checkbox", null, "Care Skills", 6);
            Add(care?.Id, auPair?.Id, "schoolPickupDropoff", "School pickup and drop-off", "checkbox", null, "Education", 7);
            Add(care?.Id, auPair?.Id, "homeworkAssistance", "Homework assistance", "checkbox", null, "Education", 8);
            Add(care?.Id, auPair?.Id, "activityPlanning", "Activity planning and facilitation", "checkbox", null, "Education", 9);
            Add(care?.Id, auPair?.Id, "lightHousekeeping", "Light housekeeping related to child care", "checkbox", null, "Household", 10);
            Add(care?.Id, auPair?.Id, "overnightCare", "Overnight / sleep-in care", "checkbox", null, "Availability", 11);
            Add(care?.Id, auPair?.Id, "liveInAvailable", "Live-in available", "checkbox", null, "Availability", 12);
            Add(care?.Id, auPair?.Id, "liveOutAvailable", "Live-out available", "checkbox", null, "Availability", 13);
            Add(care?.Id, auPair?.Id, "driversLicense", "Driver's licence", "checkbox", null, "Transport", 14);
            Add(care?.Id, auPair?.Id, "ownVehicle", "Own vehicle", "checkbox", null, "Transport", 15);
            Add(care?.Id, auPair?.Id, "swimSupervision", "Swimming supervision", "checkbox", null, "Safety", 16);
            Add(care?.Id, auPair?.Id, "specialNeedsExperience", "Special needs / disability experience", "checkbox", null, "Care Skills", 17);
            Add(care?.Id, auPair?.Id, "firstAidTrained", "First aid trained", "checkbox", null, "Safety", 18);
            Add(care?.Id, auPair?.Id, "languagesSpoken", "Languages spoken", "multiselect", ["English", "Afrikaans", "Zulu", "Xhosa", "Sotho", "Tswana", "Other"], "Languages", 19);
            Add(care?.Id, auPair?.Id, "yearsExperience", "Years au pair experience", "number", null, null, 20);

            // Babysitter (B6S9T)
            Add(care?.Id, babysitter?.Id, "clientAgeGroups", "Age groups you care for", "multiselect", ["Infant (0–12 months)", "Toddler (1–3 years)", "Preschool (3–5 years)", "School-age (6–12 years)", "Teen (13+)"], "Age Groups", 1);
            Add(care?.Id, babysitter?.Id, "infantCare", "Infant care (0–12 months)", "checkbox", null, "Care Skills", 2);
            Add(care?.Id, babysitter?.Id, "toddlerCare", "Toddler care (1–3 years)", "checkbox", null, "Care Skills", 3);
            Add(care?.Id, babysitter?.Id, "bathingDressing", "Bathing and dressing", "checkbox", null, "Care Skills", 4);
            Add(care?.Id, babysitter?.Id, "bedtimeRoutines", "Bedtime routines", "checkbox", null, "Care Skills", 5);
            Add(care?.Id, babysitter?.Id, "mealPreparation", "Meal / snack preparation", "checkbox", null, "Care Skills", 6);
            Add(care?.Id, babysitter?.Id, "homeworkAssistance", "Homework assistance", "checkbox", null, "Education", 7);
            Add(care?.Id, babysitter?.Id, "activityPlay", "Indoor and outdoor play activities", "checkbox", null, "Education", 8);
            Add(care?.Id, babysitter?.Id, "eveningCare", "Evening babysitting", "checkbox", null, "Availability", 9);
            Add(care?.Id, babysitter?.Id, "overnightCare", "Overnight care", "checkbox", null, "Availability", 10);
            Add(care?.Id, babysitter?.Id, "weekendAvailability", "Weekend availability", "checkbox", null, "Availability", 11);
            Add(care?.Id, babysitter?.Id, "holidayCare", "School holiday care", "checkbox", null, "Availability", 12);
            Add(care?.Id, babysitter?.Id, "specialNeedsExperience", "Special needs experience", "checkbox", null, "Care Skills", 13);
            Add(care?.Id, babysitter?.Id, "firstAidTrained", "First aid trained", "checkbox", null, "Safety", 14);
            Add(care?.Id, babysitter?.Id, "ownTransport", "Own transport available", "checkbox", null, "Transport", 15);
            Add(care?.Id, babysitter?.Id, "yearsExperience", "Years babysitting experience", "number", null, null, 16);

            // ECD Practitioner (E7D3P)
            Add(care?.Id, ecdPractitioner?.Id, "ageGroups", "Age groups you work with", "multiselect", ["Infant / Toddler (0–2 years)", "Toddler (2–3 years)", "Junior Pre-school (3–4 years)", "Senior Pre-school (4–5 years)", "Grade R (5–6 years)"], "Age Groups", 1);
            Add(care?.Id, ecdPractitioner?.Id, "developmentalAssessments", "Child developmental assessments", "checkbox", null, "ECD Skills", 2);
            Add(care?.Id, ecdPractitioner?.Id, "learningProgramDesign", "Learning programme design", "checkbox", null, "ECD Skills", 3);
            Add(care?.Id, ecdPractitioner?.Id, "schoolReadiness", "School readiness facilitation", "checkbox", null, "ECD Skills", 4);
            Add(care?.Id, ecdPractitioner?.Id, "earlyLiteracy", "Early literacy and language development", "checkbox", null, "ECD Skills", 5);
            Add(care?.Id, ecdPractitioner?.Id, "earlyNumeracy", "Early numeracy / mathematics", "checkbox", null, "ECD Skills", 6);
            Add(care?.Id, ecdPractitioner?.Id, "creativeArts", "Creative arts and play-based learning", "checkbox", null, "ECD Skills", 7);
            Add(care?.Id, ecdPractitioner?.Id, "behaviourManagement", "Positive behaviour management", "checkbox", null, "ECD Skills", 8);
            Add(care?.Id, ecdPractitioner?.Id, "physicalDevelopment", "Gross and fine motor development activities", "checkbox", null, "ECD Skills", 9);
            Add(care?.Id, ecdPractitioner?.Id, "healthNutrition", "Child health and nutrition knowledge", "checkbox", null, "ECD Skills", 10);
            Add(care?.Id, ecdPractitioner?.Id, "specialNeedsInclusion", "Inclusive education and special needs support", "checkbox", null, "ECD Skills", 11);
            Add(care?.Id, ecdPractitioner?.Id, "parentEngagement", "Parent and community engagement", "checkbox", null, "Communication", 12);
            Add(care?.Id, ecdPractitioner?.Id, "dailyReporting", "Daily reports and learning portfolios", "checkbox", null, "Administration", 13);
            Add(care?.Id, ecdPractitioner?.Id, "capsKnowledge", "CAPS / ECD curriculum knowledge", "checkbox", null, "Administration", 14);
            Add(care?.Id, ecdPractitioner?.Id, "safetyCompliance", "Child safety and OHS compliance", "checkbox", null, "Safety", 15);
            Add(care?.Id, ecdPractitioner?.Id, "firstAidTrained", "First aid trained", "checkbox", null, "Safety", 16);
            Add(care?.Id, ecdPractitioner?.Id, "classroomExperience", "ECD centre / classroom experience", "checkbox", null, "Environment", 17);
            Add(care?.Id, ecdPractitioner?.Id, "homeBasedECD", "Home-based ECD / crèche experience", "checkbox", null, "Environment", 18);
            Add(care?.Id, ecdPractitioner?.Id, "gradeRExperience", "Grade R teaching experience", "checkbox", null, "Environment", 19);
            Add(care?.Id, ecdPractitioner?.Id, "yearsExperience", "Years ECD experience", "number", null, null, 20);

            // ════════════════════════════════════════════════════════════════════
            // HOSPITALITY
            // ════════════════════════════════════════════════════════════════════

            // Waiter / Waitress (W8T3R)
            Add(hospitality?.Id, waiter?.Id, "restaurantExperience", "Restaurant experience", "checkbox", null, "Experience", 1);
            Add(hospitality?.Id, waiter?.Id, "hotelExperience", "Hotel / lodge experience", "checkbox", null, "Experience", 2);
            Add(hospitality?.Id, waiter?.Id, "eventExperience", "Events / functions experience", "checkbox", null, "Experience", 3);
            Add(hospitality?.Id, waiter?.Id, "barExperience", "Bar experience", "checkbox", null, "Experience", 4);
            Add(hospitality?.Id, waiter?.Id, "posExperience", "POS system experience", "checkbox", null, "Skills", 5);
            Add(hospitality?.Id, waiter?.Id, "wineFoodKnowledge", "Wine and food pairing knowledge", "checkbox", null, "Skills", 6);
            Add(hospitality?.Id, waiter?.Id, "silverServiceExperience", "Silver service / fine dining", "checkbox", null, "Skills", 7);
            Add(hospitality?.Id, waiter?.Id, "shiftAvailability", "Flexible shift availability", "checkbox", null, "Availability", 8);
            Add(hospitality?.Id, waiter?.Id, "yearsExperience", "Years hospitality experience", "number", null, null, 9);

            // Chef (C2H6F)
            Add(hospitality?.Id, chef?.Id, "cuisineTypes", "Cuisine types", "multiselect", ["South African", "Italian", "French", "Asian", "Mediterranean", "BBQ / Braai", "Pastry / Baking", "Health / Dietary", "Indian", "Middle Eastern"], "Specialisation", 1);
            Add(hospitality?.Id, chef?.Id, "restaurantKitchen", "Restaurant kitchen experience", "checkbox", null, "Experience", 2);
            Add(hospitality?.Id, chef?.Id, "cateringExperience", "Catering / events experience", "checkbox", null, "Experience", 3);
            Add(hospitality?.Id, chef?.Id, "hotelExperience", "Hotel / lodge kitchen experience", "checkbox", null, "Experience", 4);
            Add(hospitality?.Id, chef?.Id, "foodSafetyCertified", "Food safety / hygiene certified", "checkbox", null, "Certifications", 5);
            Add(hospitality?.Id, chef?.Id, "pastryCertified", "Pastry / baking specialist", "checkbox", null, "Skills", 6);
            Add(hospitality?.Id, chef?.Id, "ownKnives", "Own professional knives", "checkbox", null, "Equipment", 7);
            Add(hospitality?.Id, chef?.Id, "dietarySpecializations", "Dietary specializations (halaal, kosher, vegan)", "checkbox", null, "Skills", 8);
            Add(hospitality?.Id, chef?.Id, "yearsExperience", "Years kitchen experience", "number", null, null, 9);

            // Barista (B3R5A)
            Add(hospitality?.Id, barista?.Id, "coffeeTypes", "Coffee drinks prepared", "multiselect", ["Espresso", "Americano", "Cappuccino", "Flat White", "Latte", "Macchiato", "Cold Brew", "Pour Over", "French Press", "Specialty"], "Beverage Skills", 1);
            Add(hospitality?.Id, barista?.Id, "espressoPreparation", "Espresso machine operation", "checkbox", null, "Beverage Skills", 2);
            Add(hospitality?.Id, barista?.Id, "milkTexturing", "Milk texturing and steaming", "checkbox", null, "Beverage Skills", 3);
            Add(hospitality?.Id, barista?.Id, "latteArt", "Latte art", "checkbox", null, "Beverage Skills", 4);
            Add(hospitality?.Id, barista?.Id, "specialtyCoffee", "Specialty / single-origin coffee knowledge", "checkbox", null, "Beverage Skills", 5);
            Add(hospitality?.Id, barista?.Id, "coffeeBeanKnowledge", "Coffee bean origins and roast profiles", "checkbox", null, "Beverage Skills", 6);
            Add(hospitality?.Id, barista?.Id, "grinderCalibration", "Coffee grinder calibration", "checkbox", null, "Beverage Skills", 7);
            Add(hospitality?.Id, barista?.Id, "teaPreparation", "Tea preparation and service", "checkbox", null, "Beverage Skills", 8);
            Add(hospitality?.Id, barista?.Id, "coldBeverages", "Cold beverage preparation (cold brew, iced, smoothies)", "checkbox", null, "Beverage Skills", 9);
            Add(hospitality?.Id, barista?.Id, "equipmentMaintenance", "Commercial barista equipment maintenance", "checkbox", null, "Equipment", 10);
            Add(hospitality?.Id, barista?.Id, "posExperience", "POS system experience", "checkbox", null, "Operations", 11);
            Add(hospitality?.Id, barista?.Id, "cashHandling", "Cash handling", "checkbox", null, "Operations", 12);
            Add(hospitality?.Id, barista?.Id, "stockManagement", "Stock management and ordering", "checkbox", null, "Operations", 13);
            Add(hospitality?.Id, barista?.Id, "highVolumePeakHour", "High-volume / peak-hour service", "checkbox", null, "Experience", 14);
            Add(hospitality?.Id, barista?.Id, "cafeExperience", "Café / coffee shop experience", "checkbox", null, "Experience", 15);
            Add(hospitality?.Id, barista?.Id, "eventMobileCatering", "Event or mobile catering experience", "checkbox", null, "Experience", 16);
            Add(hospitality?.Id, barista?.Id, "foodSafetyCertified", "Food safety / hygiene certified", "checkbox", null, "Compliance", 17);
            Add(hospitality?.Id, barista?.Id, "yearsExperience", "Years barista experience", "number", null, null, 18);

            // Bartender (B4T9D)
            Add(hospitality?.Id, bartender?.Id, "cocktailTypes", "Cocktail types served", "multiselect", ["Classic Cocktails", "Contemporary Cocktails", "Mocktails", "Shooters", "Long Drinks", "Craft Beer Service"], "Beverage Skills", 1);
            Add(hospitality?.Id, bartender?.Id, "cocktailPreparation", "Cocktail preparation and mixing", "checkbox", null, "Beverage Skills", 2);
            Add(hospitality?.Id, bartender?.Id, "wineKnowledge", "Wine knowledge and service", "checkbox", null, "Beverage Skills", 3);
            Add(hospitality?.Id, bartender?.Id, "beerService", "Draught beer service", "checkbox", null, "Beverage Skills", 4);
            Add(hospitality?.Id, bartender?.Id, "spiritsKnowledge", "Spirits and liqueurs knowledge", "checkbox", null, "Beverage Skills", 5);
            Add(hospitality?.Id, bartender?.Id, "mocktailPreparation", "Mocktail preparation", "checkbox", null, "Beverage Skills", 6);
            Add(hospitality?.Id, bartender?.Id, "flairing", "Flair bartending", "checkbox", null, "Beverage Skills", 7);
            Add(hospitality?.Id, bartender?.Id, "stockControl", "Bar stock control and rotation", "checkbox", null, "Operations", 8);
            Add(hospitality?.Id, bartender?.Id, "barSetupBreakdown", "Bar setup and breakdown", "checkbox", null, "Operations", 9);
            Add(hospitality?.Id, bartender?.Id, "posExperience", "POS system experience", "checkbox", null, "Operations", 10);
            Add(hospitality?.Id, bartender?.Id, "cashHandling", "Cash handling", "checkbox", null, "Operations", 11);
            Add(hospitality?.Id, bartender?.Id, "responsibleAlcohol", "Responsible alcohol service", "checkbox", null, "Compliance", 12);
            Add(hospitality?.Id, bartender?.Id, "licenseCompliance", "Liquor legislation compliance (Liquor Act)", "checkbox", null, "Compliance", 13);
            Add(hospitality?.Id, bartender?.Id, "eventBarService", "Event and function bar service", "checkbox", null, "Experience", 14);
            Add(hospitality?.Id, bartender?.Id, "highVolumeBar", "High-volume bar experience", "checkbox", null, "Experience", 15);
            Add(hospitality?.Id, bartender?.Id, "nightclubExperience", "Nightclub / lounge experience", "checkbox", null, "Experience", 16);
            Add(hospitality?.Id, bartender?.Id, "hotelBarExperience", "Hotel / fine dining bar experience", "checkbox", null, "Experience", 17);
            Add(hospitality?.Id, bartender?.Id, "foodSafetyCertified", "Food safety / hygiene certified", "checkbox", null, "Compliance", 18);
            Add(hospitality?.Id, bartender?.Id, "yearsExperience", "Years bartending experience", "number", null, null, 19);

            // Kitchen Assistant (K5T2A)
            Add(hospitality?.Id, kitchenAssistant?.Id, "foodPrep", "Food preparation and mise en place", "checkbox", null, "Kitchen Skills", 1);
            Add(hospitality?.Id, kitchenAssistant?.Id, "vegetablePrep", "Vegetable and salad preparation", "checkbox", null, "Kitchen Skills", 2);
            Add(hospitality?.Id, kitchenAssistant?.Id, "meatPrep", "Meat and protein preparation", "checkbox", null, "Kitchen Skills", 3);
            Add(hospitality?.Id, kitchenAssistant?.Id, "dishwashing", "Commercial dishwashing and pot washing", "checkbox", null, "Kitchen Skills", 4);
            Add(hospitality?.Id, kitchenAssistant?.Id, "kitchenCleaning", "Kitchen deep cleaning", "checkbox", null, "Kitchen Skills", 5);
            Add(hospitality?.Id, kitchenAssistant?.Id, "stockRotation", "Stock rotation and FIFO", "checkbox", null, "Operations", 6);
            Add(hospitality?.Id, kitchenAssistant?.Id, "deliveryHandling", "Delivery receiving and stock handling", "checkbox", null, "Operations", 7);
            Add(hospitality?.Id, kitchenAssistant?.Id, "foodStorage", "Food storage and temperature monitoring", "checkbox", null, "Compliance", 8);
            Add(hospitality?.Id, kitchenAssistant?.Id, "allergenAwareness", "Allergen awareness", "checkbox", null, "Compliance", 9);
            Add(hospitality?.Id, kitchenAssistant?.Id, "wasteManagement", "Waste management and disposal", "checkbox", null, "Compliance", 10);
            Add(hospitality?.Id, kitchenAssistant?.Id, "fryer", "Deep fryer operation", "checkbox", null, "Equipment", 11);
            Add(hospitality?.Id, kitchenAssistant?.Id, "commercialOven", "Commercial oven / steamer operation", "checkbox", null, "Equipment", 12);
            Add(hospitality?.Id, kitchenAssistant?.Id, "heavyLifting", "Heavy lifting (20 kg+)", "checkbox", null, "Physical", 13);
            Add(hospitality?.Id, kitchenAssistant?.Id, "shiftWork", "Shift work availability", "checkbox", null, "Availability", 14);
            Add(hospitality?.Id, kitchenAssistant?.Id, "foodSafetyCertified", "Food safety / hygiene certified", "checkbox", null, "Compliance", 15);
            Add(hospitality?.Id, kitchenAssistant?.Id, "yearsExperience", "Years kitchen experience", "number", null, null, 16);

            // Cook (C6K8W)
            Add(hospitality?.Id, cook?.Id, "cuisineTypes", "Cuisine types", "multiselect", ["South African", "Continental", "African", "Italian", "Asian", "BBQ / Braai", "Pastry / Baking", "Fast Food", "Catering / Bulk", "Health / Dietary"], "Specialisation", 1);
            Add(hospitality?.Id, cook?.Id, "menuPlanning", "Menu planning and costing", "checkbox", null, "Kitchen Skills", 2);
            Add(hospitality?.Id, cook?.Id, "saucesStocks", "Sauces and stocks preparation", "checkbox", null, "Kitchen Skills", 3);
            Add(hospitality?.Id, cook?.Id, "grillBraai", "Grill / braai work", "checkbox", null, "Kitchen Skills", 4);
            Add(hospitality?.Id, cook?.Id, "deepFrying", "Deep frying", "checkbox", null, "Kitchen Skills", 5);
            Add(hospitality?.Id, cook?.Id, "ovensRoasting", "Oven roasting and baking", "checkbox", null, "Kitchen Skills", 6);
            Add(hospitality?.Id, cook?.Id, "pastryBaking", "Pastry and baking", "checkbox", null, "Kitchen Skills", 7);
            Add(hospitality?.Id, cook?.Id, "saladsStarters", "Salads and starters", "checkbox", null, "Kitchen Skills", 8);
            Add(hospitality?.Id, cook?.Id, "desserts", "Dessert preparation", "checkbox", null, "Kitchen Skills", 9);
            Add(hospitality?.Id, cook?.Id, "portionControl", "Portion control and plating", "checkbox", null, "Kitchen Skills", 10);
            Add(hospitality?.Id, cook?.Id, "batchCooking", "Batch cooking and catering volumes", "checkbox", null, "Kitchen Skills", 11);
            Add(hospitality?.Id, cook?.Id, "dietaryRequirements", "Dietary requirements (halaal, kosher, vegan, gluten-free)", "checkbox", null, "Specialisation", 12);
            Add(hospitality?.Id, cook?.Id, "allergenAwareness", "Allergen awareness and labelling", "checkbox", null, "Compliance", 13);
            Add(hospitality?.Id, cook?.Id, "foodStorage", "Food storage, FIFO, and temperature control", "checkbox", null, "Compliance", 14);
            Add(hospitality?.Id, cook?.Id, "haccpKnowledge", "HACCP / food safety system knowledge", "checkbox", null, "Compliance", 15);
            Add(hospitality?.Id, cook?.Id, "highVolumeKitchen", "High-volume kitchen experience", "checkbox", null, "Experience", 16);
            Add(hospitality?.Id, cook?.Id, "ownKnives", "Own professional knives", "checkbox", null, "Equipment", 17);
            Add(hospitality?.Id, cook?.Id, "shiftWork", "Shift work availability", "checkbox", null, "Availability", 18);
            Add(hospitality?.Id, cook?.Id, "foodSafetyCertified", "Food safety / hygiene certified", "checkbox", null, "Compliance", 19);
            Add(hospitality?.Id, cook?.Id, "yearsExperience", "Years cooking experience", "number", null, null, 20);

            // Catering Assistant (C7G3A)
            Add(hospitality?.Id, cateringAssistant?.Id, "eventSetupTeardown", "Event setup and teardown", "checkbox", null, "Event Skills", 1);
            Add(hospitality?.Id, cateringAssistant?.Id, "buffetService", "Buffet setup and service", "checkbox", null, "Event Skills", 2);
            Add(hospitality?.Id, cateringAssistant?.Id, "foodPlating", "Food plating and presentation", "checkbox", null, "Event Skills", 3);
            Add(hospitality?.Id, cateringAssistant?.Id, "beverageService", "Beverage service at events", "checkbox", null, "Event Skills", 4);
            Add(hospitality?.Id, cateringAssistant?.Id, "foodPortioning", "Food portioning and distribution", "checkbox", null, "Event Skills", 5);
            Add(hospitality?.Id, cateringAssistant?.Id, "transportOfFood", "Food transportation and delivery to events", "checkbox", null, "Logistics", 6);
            Add(hospitality?.Id, cateringAssistant?.Id, "equipmentSetup", "Catering equipment setup and breakdown", "checkbox", null, "Logistics", 7);
            Add(hospitality?.Id, cateringAssistant?.Id, "dishwashing", "Dishwashing and equipment cleaning", "checkbox", null, "Cleaning", 8);
            Add(hospitality?.Id, cateringAssistant?.Id, "heavyLifting", "Heavy lifting and carrying", "checkbox", null, "Physical", 9);
            Add(hospitality?.Id, cateringAssistant?.Id, "outdoorCatering", "Outdoor / on-site catering experience", "checkbox", null, "Experience", 10);
            Add(hospitality?.Id, cateringAssistant?.Id, "corporateEvents", "Corporate event catering experience", "checkbox", null, "Experience", 11);
            Add(hospitality?.Id, cateringAssistant?.Id, "weddingEvents", "Wedding / formal event catering", "checkbox", null, "Experience", 12);
            Add(hospitality?.Id, cateringAssistant?.Id, "ownTransport", "Own transport available", "checkbox", null, "Logistics", 13);
            Add(hospitality?.Id, cateringAssistant?.Id, "foodSafetyCertified", "Food safety / hygiene certified", "checkbox", null, "Compliance", 14);
            Add(hospitality?.Id, cateringAssistant?.Id, "yearsExperience", "Years catering experience", "number", null, null, 15);

            // Restaurant Supervisor (R8S6V)
            Add(hospitality?.Id, restaurantSupervisor?.Id, "restaurantType", "Restaurant / venue type", "multiselect", ["Fine Dining", "Casual Dining", "Fast Food / QSR", "Hotel Restaurant", "Café", "Events / Functions"], "Experience", 1);
            Add(hospitality?.Id, restaurantSupervisor?.Id, "teamSizeManaged", "Team size managed", "select", ["1–5 staff", "6–10 staff", "11–20 staff", "20+ staff"], "Leadership", 2);
            Add(hospitality?.Id, restaurantSupervisor?.Id, "shiftManagement", "Shift management and staff scheduling", "checkbox", null, "Leadership", 3);
            Add(hospitality?.Id, restaurantSupervisor?.Id, "teamLeadership", "Team leadership and motivation", "checkbox", null, "Leadership", 4);
            Add(hospitality?.Id, restaurantSupervisor?.Id, "staffTraining", "Staff training and development", "checkbox", null, "Leadership", 5);
            Add(hospitality?.Id, restaurantSupervisor?.Id, "performanceManagement", "Staff performance management", "checkbox", null, "Leadership", 6);
            Add(hospitality?.Id, restaurantSupervisor?.Id, "customerComplaintRes", "Customer complaint resolution", "checkbox", null, "Customer Service", 7);
            Add(hospitality?.Id, restaurantSupervisor?.Id, "tableManagement", "Table management and floor operations", "checkbox", null, "Operations", 8);
            Add(hospitality?.Id, restaurantSupervisor?.Id, "reservationManagement", "Reservation management", "checkbox", null, "Operations", 9);
            Add(hospitality?.Id, restaurantSupervisor?.Id, "posManagement", "POS system and daily reports", "checkbox", null, "Operations", 10);
            Add(hospitality?.Id, restaurantSupervisor?.Id, "cashupProcedures", "Cashup and end-of-day procedures", "checkbox", null, "Operations", 11);
            Add(hospitality?.Id, restaurantSupervisor?.Id, "stockControl", "Food and beverage stock control", "checkbox", null, "Operations", 12);
            Add(hospitality?.Id, restaurantSupervisor?.Id, "supplierRelations", "Supplier orders and relations", "checkbox", null, "Operations", 13);
            Add(hospitality?.Id, restaurantSupervisor?.Id, "openingClosing", "Opening and closing procedures", "checkbox", null, "Operations", 14);
            Add(hospitality?.Id, restaurantSupervisor?.Id, "qualityControl", "Food and service quality control", "checkbox", null, "Quality", 15);
            Add(hospitality?.Id, restaurantSupervisor?.Id, "healthSafetyCompliance", "Health, safety, and hygiene compliance", "checkbox", null, "Compliance", 16);
            Add(hospitality?.Id, restaurantSupervisor?.Id, "menuKnowledge", "Menu knowledge and staff briefings", "checkbox", null, "Quality", 17);
            Add(hospitality?.Id, restaurantSupervisor?.Id, "eventCoordination", "Function and event coordination", "checkbox", null, "Experience", 18);
            Add(hospitality?.Id, restaurantSupervisor?.Id, "foodSafetyCertified", "Food safety / hygiene certified", "checkbox", null, "Compliance", 19);
            Add(hospitality?.Id, restaurantSupervisor?.Id, "yearsExperience", "Years supervisory experience", "number", null, null, 20);

            // ════════════════════════════════════════════════════════════════════
            // PERSONAL CARE
            // ════════════════════════════════════════════════════════════════════

            // Barber (B7R2B)
            Add(personalCare?.Id, barber?.Id, "clientTypes", "Client types served", "multiselect", ["Men", "Women", "Children"], "Services", 1);
            Add(personalCare?.Id, barber?.Id, "hairCutting", "Hair cutting & trimming", "checkbox", null, "Services", 2);
            Add(personalCare?.Id, barber?.Id, "fadeCuts", "Fade cuts & taper fades", "checkbox", null, "Services", 3);
            Add(personalCare?.Id, barber?.Id, "skinFade", "Skin / bald fades", "checkbox", null, "Services", 4);
            Add(personalCare?.Id, barber?.Id, "beardGrooming", "Beard shaping & grooming", "checkbox", null, "Services", 5);
            Add(personalCare?.Id, barber?.Id, "hotTowelShave", "Hot towel shaves", "checkbox", null, "Services", 6);
            Add(personalCare?.Id, barber?.Id, "razorWork", "Straight razor & razor techniques", "checkbox", null, "Services", 7);
            Add(personalCare?.Id, barber?.Id, "hairColoring", "Hair colouring", "checkbox", null, "Services", 8);
            Add(personalCare?.Id, barber?.Id, "ownEquipment", "Own professional clippers & equipment", "checkbox", null, "Equipment", 9);
            Add(personalCare?.Id, barber?.Id, "mobileService", "Mobile / on-site service available", "checkbox", null, "Availability", 10);
            Add(personalCare?.Id, barber?.Id, "appointmentScheduling", "Appointment scheduling experience", "checkbox", null, "Operations", 11);
            Add(personalCare?.Id, barber?.Id, "posExperience", "POS / cash handling experience", "checkbox", null, "Operations", 12);
            Add(personalCare?.Id, barber?.Id, "yearsExperience", "Years barbering experience", "number", null, null, 13);

            // Hair Stylist (H5S8T)
            Add(personalCare?.Id, hairStylist?.Id, "clientTypes", "Client types served", "multiselect", ["Men", "Women", "Children"], "Services", 1);
            Add(personalCare?.Id, hairStylist?.Id, "hairCutting", "Hair cutting & trimming", "checkbox", null, "Services", 2);
            Add(personalCare?.Id, hairStylist?.Id, "hairColoring", "Hair colouring & highlights", "checkbox", null, "Services", 3);
            Add(personalCare?.Id, hairStylist?.Id, "balayage", "Balayage & ombré", "checkbox", null, "Services", 4);
            Add(personalCare?.Id, hairStylist?.Id, "hairTreatments", "Hair treatments (keratin, deep conditioning, etc.)", "checkbox", null, "Services", 5);
            Add(personalCare?.Id, hairStylist?.Id, "extensions", "Hair extensions", "checkbox", null, "Services", 6);
            Add(personalCare?.Id, hairStylist?.Id, "stylingBlowDry", "Styling & blow drying", "checkbox", null, "Services", 7);
            Add(personalCare?.Id, hairStylist?.Id, "bridalEventStyling", "Bridal & event styling", "checkbox", null, "Services", 8);
            Add(personalCare?.Id, hairStylist?.Id, "ownEquipment", "Own professional equipment", "checkbox", null, "Equipment", 9);
            Add(personalCare?.Id, hairStylist?.Id, "mobileService", "Mobile / on-site service available", "checkbox", null, "Availability", 10);
            Add(personalCare?.Id, hairStylist?.Id, "appointmentScheduling", "Appointment scheduling experience", "checkbox", null, "Operations", 11);
            Add(personalCare?.Id, hairStylist?.Id, "posExperience", "POS / cash handling experience", "checkbox", null, "Operations", 12);
            Add(personalCare?.Id, hairStylist?.Id, "yearsExperience", "Years hair styling experience", "number", null, null, 13);

            // Makeup Artist (M4U2A) — only seeded if the occupation exists
            if (makeupArtist != null)
            {
                Add(personalCare?.Id, makeupArtist.Id, "bridalMakeup", "Bridal makeup", "checkbox", null, "Services", 1);
                Add(personalCare?.Id, makeupArtist.Id, "specialOccasionMakeup", "Special occasion makeup (events, matric dances, birthdays)", "checkbox", null, "Services", 2);
                Add(personalCare?.Id, makeupArtist.Id, "glamMakeup", "Full glam makeup", "checkbox", null, "Services", 3);
                Add(personalCare?.Id, makeupArtist.Id, "naturalMakeup", "Natural / everyday makeup", "checkbox", null, "Services", 4);
                Add(personalCare?.Id, makeupArtist.Id, "airbrushing", "Airbrush makeup", "checkbox", null, "Services", 5);
                Add(personalCare?.Id, makeupArtist.Id, "editorialFashion", "Editorial & fashion makeup", "checkbox", null, "Services", 6);
                Add(personalCare?.Id, makeupArtist.Id, "tvFilmMakeup", "TV & film makeup", "checkbox", null, "Services", 7);
                Add(personalCare?.Id, makeupArtist.Id, "sfxMakeup", "SFX / special effects makeup", "checkbox", null, "Services", 8);
                Add(personalCare?.Id, makeupArtist.Id, "lashApplication", "Lash application", "checkbox", null, "Skills", 9);
                Add(personalCare?.Id, makeupArtist.Id, "skinPrep", "Skin preparation & priming", "checkbox", null, "Skills", 10);
                Add(personalCare?.Id, makeupArtist.Id, "colourMatching", "Skin tone & colour matching", "checkbox", null, "Skills", 11);
                Add(personalCare?.Id, makeupArtist.Id, "productBrands", "Product brands used", "multiselect", ["MAC Cosmetics", "Fenty Beauty", "Estée Lauder", "Maybelline", "NYX", "Charlotte Tilbury", "NARS", "Benefit", "Other"], "Products", 12);
                Add(personalCare?.Id, makeupArtist.Id, "mobileService", "Mobile / on-site service available", "checkbox", null, "Availability", 13);
                Add(personalCare?.Id, makeupArtist.Id, "ownKit", "Own professional makeup kit", "checkbox", null, "Equipment", 14);
                Add(personalCare?.Id, makeupArtist.Id, "portfolioAvailable", "Portfolio / lookbook available", "checkbox", null, "Equipment", 15);
                Add(personalCare?.Id, makeupArtist.Id, "yearsExperience", "Years makeup experience", "number", null, null, 16);
            }

            if (fields.Count > 0)
            {
                await context.OccupationCapabilityFields.AddRangeAsync(fields);
                await context.SaveChangesAsync();
            }
        }
    }
}
