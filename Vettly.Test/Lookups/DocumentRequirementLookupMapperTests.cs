// <copyright file="DocumentRequirementLookupMapperTests.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Test.Lookups
{
    using Vettly.Dto.Response;
    using Vettly.Enums;
    using Vettly.Service;
    using Vettly.Utilities;

    /// <summary>Covers mapping the global and occupation-specific document requirement lookups, and the document requirements endpoint.</summary>
    public class DocumentRequirementLookupMapperTests
    {
        /// <summary>Verifies that the base requirements include the four global onboarding document types with their expected required flags.</summary>
        [Fact]
        public void CreateBaseRequirements_ReturnsGlobalOnboardingRequirements()
        {
            var requirements = DocumentRequirementLookupMapper.CreateBaseRequirements();

            Assert.Equal(4, requirements.Count);
            AssertRequirement(requirements, DocumentType.Identity, true);
            AssertRequirement(requirements, DocumentType.ProofOfAddress, true);
            AssertRequirement(requirements, DocumentType.Passport, false);
            AssertRequirement(requirements, DocumentType.DriverLicense, false);
        }

        /// <summary>Verifies that an occupation-specific requirement source is mapped to a lookup with the occupation and category metadata, allowed content types, and max file size.</summary>
        [Fact]
        public void CreateOccupationRequirements_ReturnsOccupationMetadata()
        {
            var requirements = DocumentRequirementLookupMapper.CreateOccupationRequirements(
            [
                new DocumentRequirementLookupSource(DocumentType.PoliceClearance, true, 12, "Care worker", "Health"),
            ]);

            var requirement = Assert.Single(requirements);
            Assert.Equal(DocumentType.PoliceClearance, requirement.DocumentType);
            Assert.Equal("Police clearance", requirement.Name);
            Assert.True(requirement.IsRequired);
            Assert.Equal(12, requirement.OccupationId);
            Assert.Equal("Care worker", requirement.OccupationName);
            Assert.Equal("Health", requirement.CategoryName);
            Assert.Contains("application/pdf", requirement.AllowedContentTypes);
            Assert.Equal(10 * 1024 * 1024, requirement.MaxFileSizeBytes);
        }

        /// <summary>Verifies that duplicate document type requirements across occupations are deduplicated, keeping the first occurrence but marking it required if any duplicate was required.</summary>
        [Fact]
        public void CreateOccupationRequirements_DeduplicatesAndMarksRequiredWhenAnyDuplicateIsRequired()
        {
            var requirements = DocumentRequirementLookupMapper.CreateOccupationRequirements(
            [
                new DocumentRequirementLookupSource(DocumentType.Qualification, false, 10, "Cook", "Hospitality"),
                new DocumentRequirementLookupSource(DocumentType.Qualification, true, 11, "Chef", "Hospitality"),
                new DocumentRequirementLookupSource(DocumentType.VehicleRegistration, false, 20, "Driver", "Transport"),
            ]);

            Assert.Equal(2, requirements.Count);

            var qualification = requirements.Single(requirement => requirement.DocumentType == DocumentType.Qualification);
            Assert.True(qualification.IsRequired);
            Assert.Equal(10, qualification.OccupationId);
            Assert.Equal("Cook", qualification.OccupationName);

            Assert.Equal(DocumentType.Qualification, requirements[0].DocumentType);
        }

        /// <summary>Verifies that the document requirements endpoint is restricted to the worker-only authorization policy.</summary>
        [Fact]
        public void GetDocumentRequirements_RequiresWorkerAuthPolicy()
        {
            var source = File.ReadAllText(GetLookupsControllerPath());

            Assert.Contains($"[Authorize(Policy = AuthPolicyConstants.{nameof(AuthPolicyConstants.WorkerOnly)})]", source);
            Assert.Contains("[HttpGet(RouteConstants.LookupDocumentRequirements)]", source);
        }

        /// <summary>Verifies that the document requirements endpoint declares its response type as a list of document requirement lookups.</summary>
        [Fact]
        public void GetDocumentRequirements_DeclaresResponseDtoListResponseType()
        {
            var source = File.ReadAllText(GetLookupsControllerPath());

            Assert.Contains("[ProducesResponseType(200, Type = typeof(ResponseDto<List<DocumentRequirementLookupDto>>))]", source);
            Assert.Contains("Task<IActionResult> GetDocumentRequirements(CancellationToken cancellationToken)", source);
        }

        private static void AssertRequirement(
            IReadOnlyCollection<DocumentRequirementLookupDto> requirements,
            DocumentType documentType,
            bool isRequired)
        {
            var requirement = requirements.Single(requirement => requirement.DocumentType == documentType);

            Assert.Equal(DocumentRequirementLookupMapper.GetLabel(documentType), requirement.Name);
            Assert.Equal(requirement.Name, requirement.Label);
            Assert.Equal(isRequired, requirement.IsRequired);
            Assert.Null(requirement.OccupationId);
        }

        private static string GetLookupsControllerPath()
        {
            return Path.GetFullPath(Path.Combine(
                AppContext.BaseDirectory,
                "..",
                "..",
                "..",
                "..",
                "Vettly.Web",
                "Controllers",
                "LookupsController.cs"));
        }
    }
}
