// <copyright file="WorkerRequirementsResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// All occupation requirements and certification types applicable to a worker's selected occupations.
    /// </summary>
    public class WorkerRequirementsResponseDto
    {
        public int WorkerProfileId { get; set; }

        public int? OccupationCategoryId { get; set; }

        public string? OccupationCategoryName { get; set; }

        public List<int> OccupationIds { get; set; } = [];

        public List<OccupationRequirementResponseDto> MandatoryRequirements { get; set; } = [];

        public List<OccupationRequirementResponseDto> RecommendedRequirements { get; set; } = [];

        public List<OccupationRequirementResponseDto> OptionalRequirements { get; set; } = [];

        public List<CertificationTypeResponseDto> RequiredCertificationTypes { get; set; } = [];

        public List<CertificationTypeResponseDto> RecommendedCertificationTypes { get; set; } = [];

        public List<CertificationTypeResponseDto> OptionalCertificationTypes { get; set; } = [];

        public List<string> MissingMandatory { get; set; } = [];

        public bool CanSubmitForVerification { get; set; }
    }
}
