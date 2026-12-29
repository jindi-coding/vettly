// <copyright file="HireRequestEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities;

using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Vettly.Entities.Account;
using Vettly.Entities.Common;
using Vettly.Enums;

/// <summary>
/// Represents an employer's formal request to hire an unlocked worker profile.
/// Drives the hire workflow from initial submission through acceptance or rejection
/// and into an active contract.
/// </summary>
[Table("HireRequest")]
public class HireRequestEntity : BaseEntity
{
    /// <summary>
    /// Foreign key to the employer profile submitting this request.
    /// </summary>
    public required int EmployerProfileId { get; set; }

    /// <summary>
    /// Navigation property to the employer profile.
    /// </summary>
    [ForeignKey(nameof(EmployerProfileId))]
    public virtual EmployerProfileEntity EmployerProfile { get; set; } = null!;

    /// <summary>
    /// Foreign key to the worker profile being requested.
    /// </summary>
    public required int WorkerProfileId { get; set; }

    /// <summary>
    /// Navigation property to the worker profile.
    /// </summary>
    [ForeignKey(nameof(WorkerProfileId))]
    public virtual WorkerProfileEntity WorkerProfile { get; set; } = null!;

    /// <summary>
    /// Foreign key to the specific occupation the employer wants the worker to fill; null if not occupation-scoped.
    /// </summary>
    public int? ProfileOccupationId { get; set; }

    /// <summary>
    /// Navigation property to the profile-occupation, if specified.
    /// </summary>
    [ForeignKey(nameof(ProfileOccupationId))]
    public virtual ProfileOccupationEntity? ProfileOccupation { get; set; }

    /// <summary>
    /// Foreign key to the profile unlock record that preceded this request; null if not unlocked first.
    /// </summary>
    public int? ProfileUnlockId { get; set; }

    /// <summary>
    /// Navigation property to the profile unlock, if applicable.
    /// </summary>
    [ForeignKey(nameof(ProfileUnlockId))]
    public virtual ProfileUnlockEntity? ProfileUnlock { get; set; }

    /// <summary>
    /// Foreign key to the employer's vehicle to be used during the engagement; null if not applicable.
    /// </summary>
    public int? EmployerVehicleId { get; set; }

    /// <summary>
    /// Navigation property to the employer vehicle, if specified.
    /// </summary>
    [ForeignKey(nameof(EmployerVehicleId))]
    public virtual VehicleEntity? EmployerVehicle { get; set; }

    /// <summary>
    /// Current workflow status of the hire request.
    /// </summary>
    public required HireRequestStatus Status { get; set; } = HireRequestStatus.Submitted;

    /// <summary>
    /// Job role or position title offered to the worker.
    /// </summary>
    public string Role { get; set; } = string.Empty;

    /// <summary>
    /// Hourly rate offered by the employer.
    /// </summary>
    [Precision(18, 2)]
    public decimal? OfferedHourlyRate { get; set; }

    /// <summary>
    /// Employer's budget rate for this engagement.
    /// </summary>
    [Precision(18, 2)]
    public decimal? BudgetRate { get; set; }

    /// <summary>
    /// Proposed start date for the engagement.
    /// </summary>
    public DateTime? ProposedStartDate { get; set; }

    /// <summary>
    /// Proposed end date for the engagement; null for open-ended roles.
    /// </summary>
    public DateTime? ProposedEndDate { get; set; }

    /// <summary>
    /// Human-readable duration of the engagement (e.g. "3 months", "Permanent").
    /// </summary>
    public string Duration { get; set; } = string.Empty;

    /// <summary>
    /// Location where the work will be performed.
    /// </summary>
    public string WorkLocation { get; set; } = string.Empty;

    /// <summary>
    /// UTC timestamp when the hire request was submitted.
    /// </summary>
    public required DateTime RequestedAt { get; set; }

    /// <summary>
    /// UTC timestamp after which the hire request is no longer valid.
    /// </summary>
    public required DateTime ExpiresAt { get; set; }

    /// <summary>
    /// UTC timestamp when the worker responded to the request; null if pending.
    /// </summary>
    public DateTime? RespondedAt { get; set; }

    /// <summary>
    /// UTC timestamp when hiring formally started (contract activated); null if not yet started.
    /// </summary>
    public DateTime? HiringStartedAt { get; set; }

    /// <summary>
    /// Optional introductory message from the employer to the worker.
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Foreign key to the budget type lookup; null if not specified.
    /// </summary>
    public int? BudgetTypeId { get; set; }

    /// <summary>
    /// Navigation property to the budget type.
    /// </summary>
    [ForeignKey(nameof(BudgetTypeId))]
    public virtual BudgetTypeLookupEntity? BudgetType { get; set; }

    /// <summary>
    /// Denormalised name of the selected budget type, captured at request time.
    /// </summary>
    public string? BudgetTypeName { get; set; }

    /// <summary>
    /// Reason provided by the worker or admin if the request was rejected.
    /// </summary>
    public string RejectionReason { get; set; } = string.Empty;

    /// <summary>
    /// Reason provided when the request was cancelled.
    /// </summary>
    public string CancelReason { get; set; } = string.Empty;

    /// <summary>
    /// Free-text details about the specific work requirements for this request.
    /// </summary>
    public string? RequirementDetails { get; set; }

    /// <summary>
    /// The hire contract created when this request was accepted and activated.
    /// </summary>
    public virtual HireContractEntity? Contract { get; set; }

    /// <summary>
    /// Full status transition history for this hire request.
    /// </summary>
    public virtual ICollection<HireStatusHistoryEntity> History { get; set; } = [];

    /// <summary>
    /// Occupation-specific requirement answers attached to this request.
    /// </summary>
    public virtual HireOccupationRequirementsEntity? OccupationRequirements { get; set; }
}
