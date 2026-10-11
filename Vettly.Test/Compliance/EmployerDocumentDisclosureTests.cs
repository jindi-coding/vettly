// <copyright file="EmployerDocumentDisclosureTests.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Test.Compliance
{
    /// <summary>Covers compliance controls on employer access to worker documents: routing through the disclosure summary service, a content-free summary DTO, and context-gated, logged disclosure decisions.</summary>
    public class EmployerDocumentDisclosureTests
    {
        /// <summary>Verifies that the employer controller's document endpoint routes through the verification disclosure service rather than reading documents directly.</summary>
        [Fact]
        public void EmployerDocumentEndpoint_UsesDisclosureSummaryService()
        {
            var controller = File.ReadAllText(GetRepoPath("Vettly.Web", "Controllers", "EmployerController.cs"));

            Assert.Contains("IVerificationDisclosureService verificationDisclosureService", controller);
            Assert.Contains("GetEmployerWorkerDocumentSummariesAsync", controller);
            Assert.Contains("EmployerWorkerDocumentSummaryDto", controller);
            Assert.DoesNotContain("GetDocumentsByWorkerProfileIdAsync", controller);
        }

        /// <summary>Verifies that the employer worker document summary DTO exposes only a masked reference and never raw file content, name, type, or path.</summary>
        [Fact]
        public void EmployerSummaryDto_DoesNotExposeRawDocumentContent()
        {
            var dto = File.ReadAllText(GetRepoPath("Vettly.Dto", "Response", "EmployerWorkerDocumentSummaryDto.cs"));

            Assert.Contains("MaskedDocumentReference", dto);
            Assert.DoesNotContain("FileBase64", dto);
            Assert.DoesNotContain("FileName", dto);
            Assert.DoesNotContain("ContentType", dto);
            Assert.DoesNotContain("FilePath", dto);
        }

        /// <summary>Verifies that the disclosure service denies access when the employer has no active unlock, hire request, or engagement context, and logs both the disclosure decision and the sensitive-data access attempt.</summary>
        [Fact]
        public void DisclosureService_DeniesWithoutContextAndLogsAttempts()
        {
            var service = File.ReadAllText(GetRepoPath("Vettly.Service", "VerificationDisclosureService.cs"));

            Assert.Contains("HasDisclosureContext", service);
            Assert.Contains("Employer has no active unlock, hire request, or engagement context", service);
            Assert.Contains("SensitiveDataAccessLogEntity", service);
            Assert.Contains("VerificationDisclosureEntity", service);
            Assert.Contains("WasAllowed = allowed", service);
            Assert.False(service.Contains("FileBase64", StringComparison.OrdinalIgnoreCase));
        }

        private static string GetRepoPath(params string[] parts)
        {
            return Path.GetFullPath(Path.Combine(new[] { AppContext.BaseDirectory, "..", "..", "..", ".." }.Concat(parts).ToArray()));
        }
    }
}
