// <copyright file="VerificationRetryEligibilityDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    using Vettly.Enums;

    public sealed class VerificationRetryEligibilityDto
    {
        public bool IsEligible { get; set; }

        public string Reason { get; set; } = string.Empty;

        public VerificationStatus Status { get; set; }

        public int? ProviderHttpStatusCode { get; set; }

        public string? ProviderStatus { get; set; }

        public int RetryCount { get; set; }
    }
}
