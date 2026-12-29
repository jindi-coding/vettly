// <copyright file="VerificationProviderLogResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    using Vettly.Enums;

    public sealed class VerificationProviderLogResponseDto
    {
        public int Id { get; set; }

        public VerificationProviderType ProviderType { get; set; }

        public string Operation { get; set; } = string.Empty;

        public int? HttpStatusCode { get; set; }

        public string ProviderReferenceId { get; set; } = string.Empty;

        public string? ProviderRequestId { get; set; }

        public string? ProviderTransactionId { get; set; }

        public decimal? RemainingCredits { get; set; }

        public bool WasSuccessful { get; set; }

        public string Summary { get; set; } = string.Empty;

        public string? FailureReason { get; set; }

        public string ActorUserId { get; set; } = string.Empty;

        public DateTime OccurredAt { get; set; }
    }
}
