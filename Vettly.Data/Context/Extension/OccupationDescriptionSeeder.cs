// <copyright file="OccupationDescriptionSeeder.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Data.Context.Extension
{
    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// Seeds the Description field on Occupation rows.
    /// Only updates rows where Description is currently NULL so re-runs are safe.
    /// </summary>
    internal static class OccupationDescriptionSeeder
    {
        private static readonly Dictionary<string, string> DescriptionsByCode = new(StringComparer.OrdinalIgnoreCase)
        {
            // ── TRANSPORT ────────────────────────────────────────────────────────
            ["J5N0C"] =
                "Provides passenger transport via e-hailing platforms such as Uber, Bolt, and inDrive. " +
                "Drivers use their own vehicles to pick up and drop off clients based on app-based bookings.",

            ["K8L3M"] =
                "Delivers parcels, documents, and goods to homes and businesses. May use a motorcycle, " +
                "car, or light delivery vehicle and operates locally or inter-provincially.",

            ["T4R7D"] =
                "Operates heavy-duty trucks to transport cargo over short and long distances, including " +
                "cross-border routes. May handle flatbed, tanker, refrigerated, or hazmat loads.",

            ["X1T9D"] =
                "Provides metered or e-hailing taxi services using a sedan, minibus, or SUV. Transports " +
                "individual or group passengers, including airport transfers and event shuttles.",

            // ── TECHNICAL ────────────────────────────────────────────────────────
            ["E2L5C"] =
                "Installs, maintains, and repairs electrical systems in residential, commercial, and " +
                "industrial settings. Work includes wiring, switchboard installation, fault finding, " +
                "and compliance certification.",

            ["P9L6B"] =
                "Installs and maintains water supply, drainage, and sanitation systems. Tasks include " +
                "leak repairs, geyser installation, pipe fitting, and compliance certification.",

            ["M3C7H"] =
                "Services, diagnoses, and repairs motor vehicles including passenger cars, trucks, and " +
                "heavy machinery. Specialisations include engine rebuilds, electrical diagnostics, and " +
                "on-site mobile repair.",

            ["T8N4K"] =
                "Installs, maintains, and repairs technical systems such as HVAC, CCTV, fibre optic " +
                "networks, IT infrastructure, and home appliances.",

            // ── DOMESTIC SERVICES ────────────────────────────────────────────────
            ["D4C7L"] =
                "Provides professional cleaning services for homes, offices, and rental properties. " +
                "Services range from routine maintenance cleaning to deep cleans, laundry, and " +
                "Airbnb turnovers.",

            ["G8R2M"] =
                "Maintains and improves outdoor spaces through lawn mowing, hedge trimming, garden " +
                "maintenance, irrigation, and general landscaping.",

            ["C1T5K"] =
                "Manages and maintains a property on behalf of owners or employers. Duties include " +
                "cleaning, minor repairs, basic security, and general upkeep.",

            // ── LOGISTICS & WAREHOUSE ────────────────────────────────────────────
            ["W2H4R"] =
                "Performs tasks within a warehouse or distribution centre, including picking and packing, " +
                "stock handling, receiving goods, and operating scanning equipment.",

            ["F7L9O"] =
                "Operates forklifts and similar material-handling equipment to move, stack, and store " +
                "goods within warehouses, factories, and logistics hubs.",

            // ── CARE & SUPPORT ───────────────────────────────────────────────────
            ["C4R7G"] =
                "Provides personal care and support to elderly individuals, people with disabilities, " +
                "or those recovering from illness or surgery. Services include medication management, " +
                "bathing assistance, and companionship.",

            ["C9H2W"] =
                "Provides supervised care and developmental support for children in a home or facility " +
                "setting. Services include playtime, school pickup, homework help, and meal preparation.",

            ["C6C3G"] =
                "A dedicated carer for young children, combining personal care, developmental activities, " +
                "and household support to assist families with infants, toddlers, and school-age children.",

            // ── HOSPITALITY ──────────────────────────────────────────────────────
            ["B3R5A"] =
                "Prepares and serves espresso-based drinks, specialty coffees, teas, and cold beverages " +
                "in cafés, restaurants, and hotels. A skilled barista understands coffee origins, roast " +
                "profiles, extraction, and milk texturing, and plays a key role in the customer experience.",

            ["B4T9D"] =
                "Prepares and serves alcoholic and non-alcoholic beverages behind a bar in restaurants, " +
                "hotels, nightclubs, and at events. Bartenders mix cocktails, manage bar stock, ensure " +
                "responsible alcohol service, and maintain a high standard of customer engagement.",

            ["K5T2A"] =
                "Supports the kitchen team with food preparation, cleaning, dishwashing, and stock " +
                "handling. Kitchen assistants are the backbone of a busy kitchen, ensuring workstations " +
                "are clean, stocked, and ready so chefs and cooks can operate efficiently.",

            ["C6K8W"] =
                "Prepares and cooks food across a range of cuisine types in restaurants, hotels, " +
                "catering companies, and staff canteens. Cooks follow standardised recipes, manage " +
                "food safety and portion control, and may specialise in specific stations or cuisines.",

            ["C7G3A"] =
                "Assists catering teams at events, functions, and corporate venues with food service, " +
                "buffet setup, equipment transportation, and cleanup. Catering assistants ensure smooth " +
                "food and beverage delivery at weddings, conferences, and large-scale events.",

            ["R8S6V"] =
                "Oversees front-of-house operations, manages service staff, and ensures food and " +
                "beverage quality and customer satisfaction standards are consistently met. Restaurant " +
                "supervisors handle shift management, staff training, cash-up, and complaint resolution.",

            ["W8T3R"] =
                "Provides food and beverage service in restaurants, hotels, and at events. Responsibilities " +
                "include taking orders, serving meals, managing payments, and delivering a high standard " +
                "of customer experience.",

            ["C2H6F"] =
                "Prepares, cooks, and presents meals in professional kitchen environments including " +
                "restaurants, hotels, catering companies, and private events. May specialise in specific " +
                "cuisines or dietary requirements.",

            // ── CARE & SUPPORT (additional) ──────────────────────────────────────
            ["A5P8R"] =
                "Lives with or visits a family to provide dedicated childcare, school support, and light " +
                "household duties. Au pairs typically work set hours in exchange for accommodation, meals, " +
                "and a stipend, and are well-suited to families needing consistent, trusted in-home care.",

            ["B6S9T"] =
                "Provides flexible, on-demand childcare for families on evenings, weekends, and school " +
                "holidays. Babysitters supervise children, manage bedtime routines, and ensure safety — " +
                "without the full household and transport responsibilities of an au pair.",

            ["E7D3P"] =
                "An ECD (Early Childhood Development) Practitioner designs and delivers structured learning " +
                "programmes for children aged 0–6, supporting cognitive, social, emotional, and physical " +
                "development. They work in crèches, ECD centres, Grade R classrooms, and home-based settings.",

            // ── PERSONAL CARE ────────────────────────────────────────────────────
            ["B7R2B"] =
                "Provides professional haircuts, fades, beard grooming, and shaving services. Works in " +
                "a barbershop or offers mobile service and may serve men, women, and children.",

            ["H5S8T"] =
                "Offers a full range of hair services including cutting, colouring, treatments, " +
                "extensions, and styling. May work in a salon or offer mobile appointments for men, " +
                "women, and children.",

            ["M4U2A"] =
                "Applies professional makeup for weddings, events, photoshoots, film, and TV. Skilled " +
                "in techniques ranging from natural looks to full glam, airbrush, and editorial styles.",
        };

        public static async Task SeedAsync(VettlyContext context)
        {
            var occupations = await context.Occupations
                .Where(o => o.IsActive && o.Description == null)
                .ToListAsync();

            if (occupations.Count == 0)
            {
                return;
            }

            foreach (var occupation in occupations)
            {
                if (DescriptionsByCode.TryGetValue(occupation.Code, out var description))
                {
                    occupation.Description = description;
                    occupation.UpdatedUser = "Vettly";
                    occupation.UpdatedDate = DateTime.UtcNow;
                }
            }

            await context.SaveChangesAsync();
        }
    }
}
