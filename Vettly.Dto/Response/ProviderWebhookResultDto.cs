// <copyright file="ProviderWebhookResultDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    using Vettly.Enums;

    /// <summary>
    /// Normalized payment provider webhook event.
    /// </summary>
    public class ProviderWebhookResultDto
    {
        public string EventId { get; set; } = string.Empty;

        public string PaymentReference { get; set; } = string.Empty;

        public string ProviderReference { get; set; } = string.Empty;

        public string ProviderTransactionId { get; set; } = string.Empty;

        public string ProviderStatus { get; set; } = string.Empty;

        public PaymentStatus PaymentStatus { get; set; }

        public DateTime? PaidAt { get; set; }

        public string FailureReason { get; set; } = string.Empty;
    }
}
