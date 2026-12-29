// <copyright file="ProfileViewEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities;

using System.ComponentModel.DataAnnotations.Schema;
using Vettly.Entities.Account;
using Vettly.Entities.Common;

/// <summary>
/// Records every time a user views a worker's profile.
/// Used to calculate DemandScore (ViewCountMultiplier) and to track engagement.
/// WasUnlocked indicates whether the viewer paid to see contact details.
/// </summary>
[Table("ProfileView")]
public class ProfileViewEntity : BaseEntity
{
    /// <summary>
    /// Foreign key to the user who viewed the profile (ServiceProvider or GeneralUser).
    /// </summary>
    public required string ViewerUserId { get; set; }

    /// <summary>
    /// Navigation property to the viewer's application user account.
    /// </summary>
    [ForeignKey(nameof(ViewerUserId))]
    public virtual ApplicationUserEntity ViewerUser { get; set; } = null!;

    /// <summary>
    /// Foreign key to the worker profile that was viewed.
    /// </summary>
    public required int ProfileId { get; set; }

    /// <summary>
    /// Navigation property to the viewed worker profile.
    /// </summary>
    [ForeignKey(nameof(ProfileId))]
    public virtual WorkerProfileEntity Profile { get; set; } = null!;

    /// <summary>
    /// UTC timestamp when the profile was viewed.
    /// </summary>
    public required DateTime ViewedAt { get; set; }

    /// <summary>
    /// Whether this view resulted in the viewer unlocking the worker's contact details.
    /// </summary>
    public bool WasUnlocked { get; set; } = false;
}
