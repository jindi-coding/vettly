// <copyright file="EmployerHireRequestDashboardItemDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Employer-facing hire request card for the hiring dashboard.
    /// </summary>
    public class EmployerHireRequestDashboardItemDto
    {
        public int Id { get; set; }

        public string WorkerProfileId { get; set; } = string.Empty;

        public string WorkerName { get; set; } = string.Empty;

        public string MaskedWorkerName { get; set; } = string.Empty;

        public string PrimaryOccupation { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public string Duration { get; set; } = string.Empty;

        public decimal? BudgetRate { get; set; }

        public int? BudgetTypeId { get; set; }

        public string? BudgetTypeName { get; set; }

        public string WorkLocation { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public DateTime? RespondedAt { get; set; }

        public bool CanStart { get; set; }

        public bool CanComplete { get; set; }

        public int? EmployerVehicleId { get; set; }
    }
}
