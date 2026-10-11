// <copyright file="VerificationStatusResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    using Vettly.Enums;

    public class VerificationStatusResponseDto
    {
        public VerificationSubjectType? SubjectType { get; set; }

        public int? SubjectId { get; set; }

        public string Status { get; set; } = "NotStarted";

        public string IdentityStatus { get; set; } = "NotStarted";

        public string SaIdStatus { get; set; } = "NotStarted";

        public string AliveDeathStatus { get; set; } = "NotStarted";

        public string FaceMatchStatus { get; set; } = "NotStarted";

        public string SelfieStatus { get; set; } = "NotStarted";

        public string CompanyStatus { get; set; } = "NotStarted";

        public string CompanyCipcStatus { get; set; } = "NotStarted";

        public string CompanyDocumentStatus { get; set; } = "NotStarted";

        public bool ConsentRequired { get; set; }

        public int ProgressPercent { get; set; }

        public string? NextAction { get; set; }

        public string? RejectionReason { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public List<VerificationRequirementResponseDto> Requirements { get; set; } = [];

        public List<VerificationRequirementResponseDto> MissingDocuments { get; set; } = [];

        public List<VerificationCheckSummaryResponseDto> Checks { get; set; } = [];

        public List<VerificationRequestResponseDto> Requests { get; set; } = [];
    }
}
