// <copyright file="VerifyDocumentOcrRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    using Vettly.Enums;

    public sealed class VerifyDocumentOcrRequestDto
    {
        public VerificationSubjectType SubjectType { get; set; }

        public int SubjectId { get; set; }

        public string DocumentType { get; set; } = "id_card";

        public string FrontImageBase64 { get; set; } = string.Empty;

        public string? BackImageBase64 { get; set; }

        public string IssuingCountry { get; set; } = "ZAF";
    }
}
