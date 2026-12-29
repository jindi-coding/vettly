// <copyright file="WorkerVerificationSummaryResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>The technical completion status of a single worker verification check.</summary>
    public sealed class WorkerVerificationCheckStatusDto
    {
        public string Status { get; set; } = "NotStarted";

        public DateTime? VerifiedAt { get; set; }
    }

    /// <summary>The technical status of the alive/deceased check, together with the Home Affairs life-status fact it determined.</summary>
    public sealed class WorkerVerificationAliveStatusDto
    {
        public string Status { get; set; } = "NotStarted";

        /// <summary>The Home Affairs alive/deceased fact: "Alive", "Deceased", "Unknown", or null if not yet checked.</summary>
        public string? Result { get; set; }

        public DateTime? CheckedAt { get; set; }
    }

    /// <summary>
    /// The consolidated worker verification status combining identity, alive/deceased, and selfie
    /// face-match facts, for display in the worker verification UI.
    /// </summary>
    public sealed class WorkerVerificationSummaryResponseDto
    {
        public int ProfileId { get; set; }

        public WorkerVerificationCheckStatusDto Identity { get; set; } = new();

        public WorkerVerificationAliveStatusDto AliveStatus { get; set; } = new();

        public WorkerVerificationCheckStatusDto Selfie { get; set; } = new();

        /// <summary>NotStarted, IdentityPending, SelfiePending, Verified, or VerificationFailed.</summary>
        public string OverallStatus { get; set; } = "NotStarted";
    }
}
