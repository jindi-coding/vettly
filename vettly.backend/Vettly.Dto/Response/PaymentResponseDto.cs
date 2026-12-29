// <copyright file="PaymentResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    using Vettly.Enums;

    /// <summary>
    /// Client-facing payment state and provider checkout information.
    /// </summary>
    public class PaymentResponseDto
    {
        public int PaymentId { get; set; }

        public string PaymentReference { get; set; } = string.Empty;

        public string Provider { get; set; } = string.Empty;

        public string ProviderReference { get; set; } = string.Empty;

        public string PaymentUrl { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public string Currency { get; set; } = string.Empty;

        public PaymentStatus Status { get; set; }

        public PaymentType PaymentType { get; set; }

        public DateTime? PaidAt { get; set; }

        public int RetryCount { get; set; }

        public DateTime? NextRetryAt { get; set; }
    }
}
