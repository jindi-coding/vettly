// <copyright file="VerifyPassportRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    using Vettly.Enums;

    public sealed class VerifyPassportRequestDto
    {
        public VerificationSubjectType SubjectType { get; set; }

        public int SubjectId { get; set; }

        public string PassportNumber { get; set; } = string.Empty;

        public string FrontImageBase64 { get; set; } = string.Empty;

        public string? BackImageBase64 { get; set; }

        public string IssuingCountry { get; set; } = "ZAF";

        public string? SelfieImageBase64 { get; set; }

        public string? ReferenceImageBase64 { get; set; }
    }
}
