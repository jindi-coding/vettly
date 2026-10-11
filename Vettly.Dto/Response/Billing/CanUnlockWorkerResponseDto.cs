// <copyright file="CanUnlockWorkerResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response.Billing;

/// <summary>
/// Indicates whether an employer can unlock a specific worker profile and what conditions must be met.
/// </summary>
public class CanUnlockWorkerResponseDto
{
    public bool CanUnlock { get; set; }

    public bool IsAlreadyUnlocked { get; set; }

    public bool HasViewCredits { get; set; }

    public int RemainingViewCredits { get; set; }

    public bool RequiresPayment { get; set; }

    public bool WorkerUnlockable { get; set; }

    public int? ProfileOccupationId { get; set; }
}
