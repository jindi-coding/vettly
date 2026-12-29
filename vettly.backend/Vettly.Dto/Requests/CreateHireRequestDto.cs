// <copyright file="CreateHireRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    using System.Text.Json;

    /// <summary>
    /// Employer request to start a hiring conversation with an unlocked worker.
    /// </summary>
    public class CreateHireRequestDto
    {
        public string WorkerProfileId { get; set; } = string.Empty;

        public int? ProfileOccupationId { get; set; }

        public decimal? OfferedHourlyRate { get; set; }

        public DateTime? ProposedStartDate { get; set; }

        public DateTime? ProposedEndDate { get; set; }

        public DateTime? ExpiresAt { get; set; }

        public string Message { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public string Duration { get; set; } = string.Empty;

        public decimal? BudgetRate { get; set; }

        public string WorkLocation { get; set; } = string.Empty;

        /// <summary>Employer vehicle to assign to this hire request (transport roles only).</summary>
        public int? EmployerVehicleId { get; set; }

        /// <summary>Occupation-specific requirement details serialized as a JSON object.</summary>
        public JsonElement? RequirementDetails { get; set; }

        /// <summary>Occupation category ID used to identify which requirements schema was used.</summary>
        public int? OccupationCategoryId { get; set; }

        /// <summary>Occupation slug identifying the category-specific requirements form to use.</summary>
        public string? OccupationSlug { get; set; }

        /// <summary>Structured occupation-specific requirements to persist alongside the hire request.</summary>
        public JsonElement? OccupationRequirements { get; set; }

        /// <summary>Draft ID to delete after the hire request is successfully created.</summary>
        public string? DraftId { get; set; }

        /// <summary>Budget type lookup ID (e.g. Per Week, Per Month, Once Off).</summary>
        public int? BudgetTypeId { get; set; }
    }
}
