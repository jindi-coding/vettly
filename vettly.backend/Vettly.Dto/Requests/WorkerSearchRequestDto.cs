// <copyright file="WorkerSearchRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    using Vettly.Enums;

    /// <summary>
    /// Search criteria for marketplace worker discovery.
    /// </summary>
    public class WorkerSearchRequestDto
    {
        public string Search { get; set; } = string.Empty;

        public int Page { get; set; } = 1;

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 9;

        public int? OccupationId { get; set; }

        public string OccupationCode { get; set; } = string.Empty;

        public int? ProvinceId { get; set; }

        public string Province { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public string VerificationStatus { get; set; } = string.Empty;

        public VerificationStatus? VerificationStatusFilter { get; set; }

        public int? MinYearsExperience { get; set; }

        public int? MinExperience { get; set; }

        public int? MaxYearsExperience { get; set; }

        public int? MaxExperience { get; set; }

        public bool? IsAvailable { get; set; }

        public decimal? MinDemandScore { get; set; }

        public decimal? MaxDemandScore { get; set; }

        public string SortBy { get; set; } = "rank";

        public bool SortDescending { get; set; } = true;

        public string SortDirection { get; set; } = "desc";
    }
}
