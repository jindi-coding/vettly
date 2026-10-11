// <copyright file="ReputationProfileResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Aggregated reputation summary for a worker or employer.
    /// </summary>
    public class ReputationProfileResponseDto
    {
        public string ProfileType { get; set; } = string.Empty;

        public decimal AverageRating { get; set; }

        public int TotalRatings { get; set; }

        public decimal TrustScore { get; set; }

        public decimal ReliabilityScore { get; set; }

        public decimal CommunicationScore { get; set; }

        public decimal ProfessionalismScore { get; set; }

        public decimal PaymentReliabilityScore { get; set; }

        public decimal CompletionScore { get; set; }

        public DateTime? LastCalculatedDate { get; set; }
    }
}
