// <copyright file="AdminWorkerPendingApprovalResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Summary of a worker profile awaiting admin approval after onboarding submission.
    /// </summary>
    public class AdminWorkerPendingApprovalResponseDto
    {
        public int WorkerProfileId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string IdentityNumber { get; set; } = string.Empty;

        public List<string> OccupationNames { get; set; } = [];

        public int CertificationCount { get; set; }

        public DateTime? OnboardingSubmittedAt { get; set; }
    }
}
