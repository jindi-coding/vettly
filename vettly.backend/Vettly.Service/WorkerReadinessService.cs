// <copyright file="WorkerReadinessService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using Microsoft.EntityFrameworkCore;
    using Vettly.Entities;
    using Vettly.Enums;
    using Vettly.Interface.Common;
    using Vettly.Interface.Services;

    /// <summary>
    /// Evaluates a worker's occupation-based mandatory requirements to determine verification readiness.
    /// </summary>
    internal class WorkerReadinessService(IUnitOfWork unitOfWork) : IWorkerReadinessService
    {
        /// <inheritdoc/>
        public async Task<WorkerReadinessResult> EvaluateAsync(int workerProfileId)
        {
            var profileOccupations = await unitOfWork.ProfileOccupationRepository.GetAllAsync(
                po => po.ProfileId == workerProfileId && po.IsActive,
                include: q => q.Include(po => po.Occupation),
                asNoTracking: true);

            if (profileOccupations.Count == 0)
            {
                return new WorkerReadinessResult
                {
                    CanSubmitForVerification = false,
                    MissingMandatoryRequirements = ["No occupations selected."],
                    CompletenessScore = 0,
                };
            }

            var occupationIds = profileOccupations.Select(po => po.OccupationId).ToList();
            var categoryId = profileOccupations[0].Occupation.OccupationCategoryId;

            var requirements = await unitOfWork.OccupationVerificationRequirements
                .GetForWorkerAsync(categoryId, occupationIds);

            var certifications = await unitOfWork.WorkerCertificationRepository
                .GetByWorkerAsync(workerProfileId);

            var capabilities = await unitOfWork.WorkerCapabilityRepository
                .GetAllByWorkerAsync(workerProfileId);

            var documents = await unitOfWork.ProfileDocumentRepository.GetAllAsync(
                d => d.ProfileId == workerProfileId && d.IsActive,
                asNoTracking: true);

            var missingMandatory = new List<string>();
            var missingRecommended = new List<string>();

            foreach (var req in requirements)
            {
                bool met = IsRequirementMet(req.RequirementType, certifications, capabilities, documents);
                if (!met)
                {
                    if (req.IsMandatory)
                    {
                        missingMandatory.Add(req.RequirementName);
                    }
                    else if (req.IsRecommended)
                    {
                        missingRecommended.Add(req.RequirementName);
                    }
                }
            }

            int total = requirements.Count(r => r.IsMandatory);
            int completed = total - missingMandatory.Count;
            int score = total > 0 ? (int)Math.Round((double)completed / total * 100) : 100;

            return new WorkerReadinessResult
            {
                CanSubmitForVerification = missingMandatory.Count == 0,
                MissingMandatoryRequirements = missingMandatory,
                MissingRecommendedRequirements = missingRecommended,
                CompletenessScore = score,
            };
        }

        /// <summary>
        /// Determines whether a specific occupation requirement type is satisfied by the worker's current documents, certifications, or capabilities.
        /// </summary>
        /// <param name="type">The requirement type to evaluate.</param>
        /// <param name="certs">The worker's current certification records.</param>
        /// <param name="capabilities">The worker's capability profile records.</param>
        /// <param name="documents">The worker's uploaded profile documents.</param>
        /// <returns><c>true</c> if the requirement is met; otherwise <c>false</c>.</returns>
        private static bool IsRequirementMet(
            OccupationRequirementType type,
            List<WorkerCertificationEntity> certs,
            List<WorkerCapabilityProfileEntity> capabilities,
            List<ProfileDocumentEntity> documents)
        {
            var validCertStatuses = new[]
            {
                CertificationVerificationStatus.Uploaded,
                CertificationVerificationStatus.UnderReview,
                CertificationVerificationStatus.Verified,
            };

            var validDocStatuses = new[]
            {
                VerificationStatus.Submitted,
                VerificationStatus.UnderReview,
                VerificationStatus.Approved,
            };
            var latestCerts = certs
                .Where(c => c.IsActive)
                .GroupBy(c => new { c.WorkerProfileId, c.OccupationSlug, c.CertificationTypeKey })
                .Select(g => g.OrderByDescending(c => c.UploadedAt).ThenByDescending(c => c.Id).First())
                .ToList();
            var latestDocs = documents
                .Where(d => d.IsActive)
                .GroupBy(d => new { d.ProfileId, d.DocumentType })
                .Select(g => g.OrderByDescending(d => d.SubmittedAt).ThenByDescending(d => d.Id).First())
                .ToList();

            return type switch
            {
                OccupationRequirementType.CapabilityProfile =>
                    capabilities.Count > 0,

                OccupationRequirementType.TradeCertificate =>
                    latestCerts.Any(c => validCertStatuses.Contains(c.Status)),

                OccupationRequirementType.ForkliftCertificate =>
                    latestCerts.Any(c => c.CertificationTypeKey.Contains("forklift") && validCertStatuses.Contains(c.Status)),

                OccupationRequirementType.FoodSafetyCertificate =>
                    latestCerts.Any(c => c.CertificationTypeKey.Contains("food") && validCertStatuses.Contains(c.Status)),

                OccupationRequirementType.FirstAidCertificate =>
                    latestCerts.Any(c => c.CertificationTypeKey.Contains("first-aid") && validCertStatuses.Contains(c.Status)),

                OccupationRequirementType.Identity =>
                    latestDocs.Any(d => d.DocumentType == DocumentType.Identity && validDocStatuses.Contains(d.Status)),

                OccupationRequirementType.CriminalCheck =>
                    latestDocs.Any(d => d.DocumentType == DocumentType.PoliceClearance && validDocStatuses.Contains(d.Status)),

                OccupationRequirementType.DriverLicense =>
                    latestDocs.Any(d => d.DocumentType == DocumentType.DriverLicense && validDocStatuses.Contains(d.Status)),

                _ => true,
            };
        }
    }
}
