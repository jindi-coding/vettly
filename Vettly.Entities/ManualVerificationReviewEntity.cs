// <copyright file="ManualVerificationReviewEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Common;
    using Vettly.Enums;

    /// <summary>
    /// Admin decision record for manual verification workflows.
    /// </summary>
    [Table("ManualVerificationReview")]
    public class ManualVerificationReviewEntity : BaseEntity
    {
        public int VerificationRequestId { get; set; }

        [ForeignKey(nameof(VerificationRequestId))]
        public virtual required VerificationRequestEntity VerificationRequest { get; set; }

        public string ReviewerUserId { get; set; } = string.Empty;

        public DateTime ReviewDate { get; set; } = DateTime.UtcNow;

        public VerificationStatus Status { get; set; }

        public string? Notes { get; set; }

        public string? RejectionReason { get; set; }

        public DateTime? ExpiryDate { get; set; }
    }
}
