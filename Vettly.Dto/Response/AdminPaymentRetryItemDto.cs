// <copyright file="AdminPaymentRetryItemDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Admin-facing payment retry queue item.
    /// </summary>
    public class AdminPaymentRetryItemDto
    {
        public int PaymentId { get; set; }

        public string PaymentReference { get; set; } = string.Empty;

        public string Provider { get; set; } = string.Empty;

        public string ProviderReference { get; set; } = string.Empty;

        public string PaymentType { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public string Currency { get; set; } = string.Empty;

        public int RetryCount { get; set; }

        public DateTime? NextRetryAt { get; set; }

        public DateTime? LastAttemptAt { get; set; }

        public DateTime CreatedAt { get; set; }

        public string OwnerName { get; set; } = string.Empty;

        public string OwnerType { get; set; } = string.Empty;

        public bool CanRetry { get; set; }

        public IReadOnlyCollection<AdminPaymentRetryHistoryDto> RetryHistory { get; set; } = [];
    }
}
