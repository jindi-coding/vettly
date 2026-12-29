// <copyright file="AdminPaymentRetryHistoryDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Audit entry shown in the admin payment retry history.
    /// </summary>
    public class AdminPaymentRetryHistoryDto
    {
        public int Id { get; set; }

        public string PaymentReference { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public string ProviderReference { get; set; } = string.Empty;

        public DateTime AttemptedAt { get; set; }

        public string Message { get; set; } = string.Empty;
    }
}
