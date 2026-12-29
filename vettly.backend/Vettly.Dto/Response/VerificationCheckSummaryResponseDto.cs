// <copyright file="VerificationCheckSummaryResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    public class VerificationCheckSummaryResponseDto
    {
        public string Key { get; set; } = string.Empty;

        public string Label { get; set; } = string.Empty;

        public string Status { get; set; } = "NotStarted";

        public string? Message { get; set; }
    }
}
