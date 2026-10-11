// <copyright file="PaymentAuditEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Common;
    using Vettly.Enums;

    /// <summary>
    /// Immutable audit entry for payment lifecycle transitions and reconciliation events.
    /// Every status change or provider callback on a payment generates one row here.
    /// </summary>
    [Table("PaymentAudit")]
    public class PaymentAuditEntity : BaseEntity
    {
        /// <summary>
        /// Foreign key to the payment this audit entry belongs to.
        /// </summary>
        public int PaymentId { get; set; }

        /// <summary>
        /// Navigation property to the associated payment.
        /// </summary>
        [ForeignKey(nameof(PaymentId))]
        public virtual required PaymentEntity Payment { get; set; }

        /// <summary>
        /// The payment status before this event occurred.
        /// </summary>
        public required PaymentStatus FromStatus { get; set; }

        /// <summary>
        /// The payment status after this event was applied.
        /// </summary>
        public required PaymentStatus ToStatus { get; set; }

        /// <summary>
        /// Name of the payment provider that triggered this event (e.g. "PayFast").
        /// </summary>
        public string Provider { get; set; } = string.Empty;

        /// <summary>
        /// Provider-supplied reference for the transaction.
        /// </summary>
        public string ProviderReference { get; set; } = string.Empty;

        /// <summary>
        /// Immutable transaction ID assigned by the payment provider.
        /// </summary>
        public string ProviderTransactionId { get; set; } = string.Empty;

        /// <summary>
        /// Type of event that caused this audit entry (e.g. "Callback", "Webhook", "Refund").
        /// </summary>
        public string EventType { get; set; } = string.Empty;

        /// <summary>
        /// Additional notes or context captured at the time of the event.
        /// </summary>
        public string Notes { get; set; } = string.Empty;

        /// <summary>
        /// UTC timestamp when this event occurred.
        /// </summary>
        public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
    }
}
