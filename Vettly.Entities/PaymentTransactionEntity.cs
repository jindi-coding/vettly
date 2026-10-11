// <copyright file="PaymentTransactionEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vettly.Entities.Common;

/// <summary>
/// Represents a detailed transaction record from a payment provider for reconciliation and audit purposes.
/// Stores provider payloads, status transitions, and failure details.
/// </summary>
[Table("PaymentTransaction")]
public class PaymentTransactionEntity : BaseEntity
{
    /// <summary>
    /// The payment this transaction is associated with.
    /// </summary>
    public required int PaymentId { get; set; }

    [ForeignKey(nameof(PaymentId))]
    public virtual PaymentEntity Payment { get; set; } = null!;

    /// <summary>
    /// The type of transaction event (e.g., "Initiated", "Callback", "Webhook", "Refund").
    /// </summary>
    public required string TransactionType { get; set; }

    /// <summary>
    /// The payment provider that processed this transaction.
    /// </summary>
    [MaxLength(80)]
    public required string Provider { get; set; }

    /// <summary>
    /// The provider's reference for this transaction.
    /// </summary>
    [MaxLength(160)]
    public string ProviderReference { get; set; } = string.Empty;

    /// <summary>
    /// The immutable transaction ID assigned by the payment provider.
    /// </summary>
    [MaxLength(160)]
    public string ProviderTransactionId { get; set; } = string.Empty;

    /// <summary>
    /// The monetary amount associated with this transaction (if applicable).
    /// </summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal? Amount { get; set; }

    /// <summary>
    /// Current status of the transaction as reported by the provider.
    /// </summary>
    public required string Status { get; set; }

    /// <summary>
    /// When the transaction was processed by the provider.
    /// </summary>
    public DateTime? ProcessedAt { get; set; }

    /// <summary>
    /// Reason for transaction failure (if applicable).
    /// </summary>
    public string? FailureReason { get; set; }

    /// <summary>
    /// The raw request payload sent to the provider.
    /// </summary>
    [MaxLength(500)]
    public string RequestPayload { get; set; } = string.Empty;

    /// <summary>
    /// The raw response payload received from the provider.
    /// </summary>
    [MaxLength(1000)]
    public string ResponsePayload { get; set; } = string.Empty;

    /// <summary>
    /// Number of times this transaction has been retried.
    /// </summary>
    public int RetryCount { get; set; }
}
