// <copyright file="AdminVerificationOperationResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    public sealed class AdminVerificationOperationResponseDto
    {
        public string Action { get; set; } = string.Empty;

        public bool StateChanged { get; set; }

        public VerificationRetryEligibilityDto? RetryEligibility { get; set; }

        public VerificationRequestResponseDto? Request { get; set; }

        public VerificationRequestResponseDto? NewRequest { get; set; }
    }
}
