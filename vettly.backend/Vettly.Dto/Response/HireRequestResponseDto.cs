// <copyright file="HireRequestResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    using System.Text.Json;
    using Vettly.Enums;

    /// <summary>
    /// Client-facing hire request state and related contract details.
    /// </summary>
    public class HireRequestResponseDto
    {
        public int Id { get; set; }

        public int EmployerProfileId { get; set; }

        public string EmployerCompanyName { get; set; } = string.Empty;

        public string WorkerProfileId { get; set; } = string.Empty;

        public int WorkerProfileNumericId { get; set; }

        public string WorkerDisplayName { get; set; } = string.Empty;

        public int? ProfileOccupationId { get; set; }

        public string OccupationName { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public string StatusLabel { get; set; } = string.Empty;

        public decimal? OfferedHourlyRate { get; set; }

        public decimal? BudgetRate { get; set; }

        public int? BudgetTypeId { get; set; }

        public string? BudgetTypeName { get; set; }

        public DateTime? ProposedStartDate { get; set; }

        public DateTime? ProposedEndDate { get; set; }

        public string Duration { get; set; } = string.Empty;

        public string WorkLocation { get; set; } = string.Empty;

        public DateTime RequestedAt { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime ExpiresAt { get; set; }

        public DateTime? RespondedAt { get; set; }

        public DateTime? HiringStartedAt { get; set; }

        public string Message { get; set; } = string.Empty;

        public string RejectionReason { get; set; } = string.Empty;

        public string CancelReason { get; set; } = string.Empty;

        public int? EmployerVehicleId { get; set; }

        public HireRequestVehicleSummaryDto? EmployerVehicle { get; set; }

        public JsonElement? RequirementDetails { get; set; }

        public int? RemainingHireCredits { get; set; }

        public HireContractResponseDto? Contract { get; set; }

        public List<HireStatusHistoryResponseDto> History { get; set; } = [];
    }
}
