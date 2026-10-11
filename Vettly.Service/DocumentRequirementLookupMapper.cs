// <copyright file="DocumentRequirementLookupMapper.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using Vettly.Dto.Response;
    using Vettly.Enums;

    /// <summary>
    /// Builds document requirement lookup DTOs for the worker onboarding lookup endpoint.
    /// </summary>
    internal static class DocumentRequirementLookupMapper
    {
        /// <summary>
        /// Returns the platform-wide base document requirements applicable to all workers regardless of occupation.
        /// </summary>
        /// <returns>A sorted list of base document requirement DTOs.</returns>
        public static List<DocumentRequirementLookupDto> CreateBaseRequirements()
        {
            return Sort(
            [
                CreateRequirement(DocumentType.Identity, true),
                CreateRequirement(DocumentType.ProofOfAddress, true),
                CreateRequirement(DocumentType.Passport, false),
                CreateRequirement(DocumentType.DriverLicense, false),
            ]);
        }

        /// <summary>
        /// Builds occupation-specific document requirement DTOs, merging duplicate document types and marking a type as required if any source requires it.
        /// </summary>
        /// <param name="sources">The occupation document requirement sources to merge.</param>
        /// <returns>A sorted list of occupation-specific document requirement DTOs.</returns>
        public static List<DocumentRequirementLookupDto> CreateOccupationRequirements(IEnumerable<DocumentRequirementLookupSource> sources)
        {
            return Sort(sources
                .GroupBy(source => source.DocumentType)
                .Select(group =>
                {
                    var first = group.First();
                    return CreateRequirement(
                        group.Key,
                        group.Any(source => source.IsRequired),
                        first.OccupationId,
                        first.OccupationName,
                        first.CategoryName);
                })
                .ToList());
        }

        /// <summary>
        /// Returns the human-readable display label for a given document type.
        /// </summary>
        /// <param name="documentType">The document type enum value.</param>
        /// <returns>The display label string.</returns>
        public static string GetLabel(DocumentType documentType)
        {
            return documentType switch
            {
                DocumentType.Identity => "Identity document",
                DocumentType.Passport => "Passport",
                DocumentType.DriverLicense => "Driver license",
                DocumentType.PoliceClearance => "Police clearance",
                DocumentType.ProofOfAddress => "Proof of address",
                DocumentType.Qualification => "Qualification",
                DocumentType.VehicleRegistration => "Vehicle registration",
                DocumentType.OperatingLicense => "Operating license",
                _ => documentType.ToString(),
            };
        }

        private static DocumentRequirementLookupDto CreateRequirement(
            DocumentType documentType,
            bool isRequired,
            int? occupationId = null,
            string occupationName = "",
            string categoryName = "")
        {
            var label = GetLabel(documentType);

            return new DocumentRequirementLookupDto
            {
                DocumentType = documentType,
                Name = label,
                Label = label,
                Description = GetDescription(documentType),
                IsRequired = isRequired,
                OccupationId = occupationId,
                OccupationName = occupationName,
                CategoryName = categoryName,
            };
        }

        private static string GetDescription(DocumentType documentType)
        {
            return documentType switch
            {
                DocumentType.Identity => "Upload a valid identity document.",
                DocumentType.Passport => "Upload a valid passport.",
                DocumentType.DriverLicense => "Upload a valid driver license.",
                DocumentType.PoliceClearance => "Upload a valid police clearance certificate.",
                DocumentType.ProofOfAddress => "Upload a recent proof of address.",
                DocumentType.Qualification => "Upload a relevant qualification document.",
                DocumentType.VehicleRegistration => "Upload a valid vehicle registration document.",
                DocumentType.OperatingLicense => "Upload a valid operating license.",
                _ => $"Upload a valid {GetLabel(documentType).ToLowerInvariant()}.",
            };
        }

        private static List<DocumentRequirementLookupDto> Sort(List<DocumentRequirementLookupDto> requirements)
        {
            return requirements
                .OrderByDescending(requirement => requirement.IsRequired)
                .ThenBy(requirement => requirement.Name)
                .ToList();
        }
    }
}
