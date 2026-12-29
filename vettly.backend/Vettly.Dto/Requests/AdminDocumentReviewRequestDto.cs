// <copyright file="AdminDocumentReviewRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    using System.Text.Json.Serialization;
    using Vettly.Enums;

    /// <summary>
    /// Admin moderation decision for a submitted worker document.
    /// </summary>
    public class AdminDocumentReviewRequestDto
    {
        public VerificationStatus Decision { get; set; }

        public string Notes { get; set; } = string.Empty;

        [JsonPropertyName("reason")]
        public string RejectionReason { get; set; } = string.Empty;

        public DateTime? ExpiresAt { get; set; }
    }
}
