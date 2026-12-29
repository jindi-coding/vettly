// <copyright file="VehicleReadinessScoreCalculator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Utilities
{
    using Vettly.Entities;
    using Vettly.Enums;

    /// <summary>
    /// Computes a document-readiness score for a vehicle based on the weighted presence of uploaded documents.
    /// </summary>
    public static class VehicleReadinessScoreCalculator
    {
        /// <summary>
        /// Weighted importance of each document type toward the overall readiness score (max 100).
        /// </summary>
        public static readonly Dictionary<VehicleDocumentType, int> Weights = new()
        {
            { VehicleDocumentType.Insurance, 30 },
            { VehicleDocumentType.LicenseDisk, 25 },
            { VehicleDocumentType.Roadworthy, 25 },
            { VehicleDocumentType.VehiclePhotos, 15 },
            { VehicleDocumentType.OwnershipDocument, 5 },
        };

        /// <summary>
        /// Calculates the total readiness score by summing weights for active, non-expired documents
        /// that are in Submitted, UnderReview, or Approved status.
        /// </summary>
        /// <param name="documents">The vehicle's uploaded documents to evaluate.</param>
        /// <returns>An integer score between 0 and 100 representing document readiness.</returns>
        public static int Calculate(IEnumerable<VehicleDocumentEntity> documents)
        {
            var now = DateTime.UtcNow;
            return documents
                .Where(d => d.IsActive
                    && (d.Status == VerificationStatus.Submitted
                        || d.Status == VerificationStatus.UnderReview
                        || d.Status == VerificationStatus.Approved)
                    && (!d.ExpiresAt.HasValue || d.ExpiresAt.Value > now))
                .Sum(d => Weights.TryGetValue(d.DocumentType, out var weight) ? weight : 0);
        }

        /// <summary>
        /// Returns a human-readable badge label corresponding to the given readiness score.
        /// </summary>
        /// <param name="score">The readiness score between 0 and 100.</param>
        /// <returns>A badge label string: "Fleet Ready", "Mostly Ready", "Getting Started", or "Docs Pending".</returns>
        public static string GetBadgeLabel(int score)
        {
            if (score >= 80)
            {
                return "Fleet Ready";
            }

            if (score >= 55)
            {
                return "Mostly Ready";
            }

            if (score >= 30)
            {
                return "Getting Started";
            }

            return "Docs Pending";
        }
    }
}
