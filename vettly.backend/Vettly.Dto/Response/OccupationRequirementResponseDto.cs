// <copyright file="OccupationRequirementResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Describes a single occupation requirement and where it is applied in the verification pipeline.
    /// </summary>
    public class OccupationRequirementResponseDto
    {
        public int Id { get; set; }

        public int? OccupationCategoryId { get; set; }

        public int? OccupationId { get; set; }

        public string RequirementCode { get; set; } = string.Empty;

        public string RequirementName { get; set; } = string.Empty;

        public string RequirementType { get; set; } = string.Empty;

        public string RequirementLevel { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsMandatory { get; set; }

        public bool IsRecommended { get; set; }

        public bool AppliesToVerification { get; set; }

        public bool AppliesToProfileCompleteness { get; set; }

        public bool AppliesToTrustScore { get; set; }

        public int DisplayOrder { get; set; }
    }
}
