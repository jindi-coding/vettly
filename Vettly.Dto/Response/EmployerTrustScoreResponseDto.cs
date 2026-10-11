// <copyright file="EmployerTrustScoreResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Aggregated trust score for an employer, derived from worker-to-employer ratings.
    /// </summary>
    public class EmployerTrustScoreResponseDto
    {
        public int EmployerProfileId { get; set; }

        public decimal AverageRatingScore { get; set; }

        public decimal PaymentReliabilityScore { get; set; }

        public decimal CommunicationScore { get; set; }

        public decimal WorkConditionsScore { get; set; }

        public decimal RespectProfessionalismScore { get; set; }

        public decimal WouldWorkAgainScore { get; set; }

        public decimal CompletedEngagementScore { get; set; }

        public decimal DisputePenaltyScore { get; set; }

        public decimal FinalEmployerTrustScore { get; set; }

        public DateTime? LastCalculatedDate { get; set; }
    }
}
