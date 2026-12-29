// <copyright file="EmailLogEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Common;

    /// <summary>
    /// Immutable record of a single transactional email send attempt, capturing recipient,
    /// type, outcome, and the Resend idempotency key used for the request.
    /// </summary>
    [Table("EmailLog")]
    public class EmailLogEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the recipient's email address.
        /// </summary>
        public required string RecipientEmail { get; set; }

        /// <summary>
        /// Gets or sets a short type tag identifying which transactional email this was (e.g. "Welcome", "SubscriptionRenewalReminder").
        /// </summary>
        public required string EmailType { get; set; }

        /// <summary>
        /// Gets or sets the email subject line that was sent.
        /// </summary>
        public required string Subject { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the send request succeeded.
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Gets or sets the error detail returned by Resend when the send failed; empty on success.
        /// </summary>
        public string ErrorMessage { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the idempotency key sent with the Resend request, used to correlate duplicate send attempts.
        /// </summary>
        public required string IdempotencyKey { get; set; }
    }
}
