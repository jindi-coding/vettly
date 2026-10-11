// <copyright file="NotificationEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vettly.Entities.Account;
using Vettly.Entities.Common;
using Vettly.Enums;

/// <summary>
/// Stores in-app notifications for all user types.
/// Triggered by verification status changes, profile views, payments, and admin actions.
/// </summary>
[Table("Notification")]
public class NotificationEntity : BaseEntity
{
    /// <summary>
    /// Foreign key to the user this notification is addressed to.
    /// </summary>
    public required string UserId { get; set; }

    /// <summary>
    /// Navigation property to the recipient user.
    /// </summary>
    [ForeignKey(nameof(UserId))]
    public virtual ApplicationUserEntity User { get; set; } = null!;

    /// <summary>
    /// Short heading displayed in the notification list.
    /// </summary>
    [MaxLength(100)]
    public required string Title { get; set; }

    /// <summary>
    /// Full notification message body.
    /// </summary>
    [MaxLength(500)]
    public required string Message { get; set; }

    /// <summary>
    /// Category of notification for filtering and icon rendering.
    /// </summary>
    public required NotificationType Type { get; set; }

    /// <summary>
    /// Whether the user has read or dismissed this notification.
    /// </summary>
    public bool IsRead { get; set; } = false;

    /// <summary>
    /// Optional deep-link route to navigate the user to relevant content (e.g. /profile/123).
    /// </summary>
    [MaxLength(200)]
    public string? ActionUrl { get; set; }

    /// <summary>
    /// Optional reference ID of the related entity (e.g. PaymentId, VerificationId).
    /// </summary>
    public int? RelatedEntityId { get; set; }

    /// <summary>
    /// UTC timestamp when the user read the notification; null if unread.
    /// </summary>
    public DateTime? ReadAt { get; set; }
}
