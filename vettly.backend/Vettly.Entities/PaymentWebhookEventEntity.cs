// <copyright file="PaymentWebhookEventEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Common;

    /// <summary>
    /// Stores processed webhook events from payment providers to prevent replay attacks
    /// and support later reconciliation.
    /// </summary>
    [Table("PaymentWebhookEvent")]
    public class PaymentWebhookEventEntity : BaseEntity
    {
        /// <summary>
        /// Name of the payment provider that sent the webhook (e.g. "PayFast", "Ozow").
        /// </summary>
        public required string Provider { get; set; }

        /// <summary>
        /// Provider-assigned unique identifier for this webhook event.
        /// </summary>
        public required string EventId { get; set; }

        /// <summary>
        /// Platform payment reference extracted from the webhook payload.
        /// </summary>
        public string PaymentReference { get; set; } = string.Empty;

        /// <summary>
        /// Provider-side transaction reference extracted from the webhook payload.
        /// </summary>
        public string ProviderReference { get; set; } = string.Empty;

        /// <summary>
        /// SHA hash of the raw payload, used to detect replay submissions.
        /// </summary>
        public string PayloadHash { get; set; } = string.Empty;

        /// <summary>
        /// Cryptographic signature of the webhook payload, as received from the provider.
        /// </summary>
        public string Signature { get; set; } = string.Empty;

        /// <summary>
        /// Whether the webhook signature and payload were validated successfully.
        /// </summary>
        public bool IsValid { get; set; }

        /// <summary>
        /// Whether this event was identified as a duplicate (replay) of a previously processed event.
        /// </summary>
        public bool WasReplay { get; set; }

        /// <summary>
        /// UTC timestamp when the webhook was received.
        /// </summary>
        public DateTime ReceivedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// UTC timestamp when the webhook was fully processed; null if still pending.
        /// </summary>
        public DateTime? ProcessedAt { get; set; }
    }
}
