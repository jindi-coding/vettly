// <copyright file="VerificationRequestResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    using Vettly.Enums;

    public class VerificationRequestResponseDto
    {
        public int Id { get; set; }

        public VerificationSubjectType SubjectType { get; set; }

        public int SubjectId { get; set; }

        public VerificationType VerificationType { get; set; }

        public VerificationStatus Status { get; set; }

        public VerificationProviderType ProviderType { get; set; }

        public VerificationCheckType? CheckType { get; set; }

        public string? ProviderReportType { get; set; }

        public string? ProviderReferenceId { get; set; }

        public string? ProviderRequestId { get; set; }

        public string? ProviderTransactionId { get; set; }

        public string? ProviderStatus { get; set; }

        public string? ProviderMode { get; set; }

        public string? SummaryResult { get; set; }

        public string? FailureReason { get; set; }

        public int RetryCount { get; set; }

        public DateTime RequestedAt { get; set; }

        public DateTime? CompletedAt { get; set; }

        public DateTime? VerifiedAt { get; set; }

        public DateTime? ExpiresAt { get; set; }

        public bool IsManualReview { get; set; }
    }
}
