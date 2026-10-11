// <copyright file="VerificationRequirementResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    public class VerificationRequirementResponseDto
    {
        public string Code { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string Level { get; set; } = "Required";

        public string Status { get; set; } = "NotStarted";

        public bool IsMandatory { get; set; } = true;

        public bool IsCompleted { get; set; }

        public bool IsMissing { get; set; } = true;

        public string? ActionHref { get; set; }

        public string? ActionLabel { get; set; }

        public string? ActionMethod { get; set; }

        public string? ActionEndpoint { get; set; }

        public Dictionary<string, object?>? ActionPayload { get; set; }

        public string? RejectionReason { get; set; }
    }
}
