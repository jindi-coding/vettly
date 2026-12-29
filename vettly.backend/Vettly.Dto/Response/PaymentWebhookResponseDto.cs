// <copyright file="PaymentWebhookResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Result of a provider webhook processing attempt.
    /// </summary>
    public class PaymentWebhookResponseDto
    {
        public string EventId { get; set; } = string.Empty;

        public string PaymentReference { get; set; } = string.Empty;

        public bool Processed { get; set; }

        public bool WasReplay { get; set; }
    }
}
