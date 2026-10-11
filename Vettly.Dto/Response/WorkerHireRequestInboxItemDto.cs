// <copyright file="WorkerHireRequestInboxItemDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Worker-facing hire request inbox item.
    /// </summary>
    public class WorkerHireRequestInboxItemDto
    {
        public int Id { get; set; }

        public string EmployerId { get; set; } = string.Empty;

        public string EmployerName { get; set; } = string.Empty;

        public string CompanyName { get; set; } = string.Empty;

        public string CompanyIndustry { get; set; } = string.Empty;

        public string CompanyEmail { get; set; } = string.Empty;

        public string CompanyPhone { get; set; } = string.Empty;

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

        public string? RejectionReason { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? RespondedAt { get; set; }

        public bool CanAccept { get; set; }

        public bool CanReject { get; set; }

        public HireRequestVehicleSummaryDto? EmployerVehicle { get; set; }
    }
}
