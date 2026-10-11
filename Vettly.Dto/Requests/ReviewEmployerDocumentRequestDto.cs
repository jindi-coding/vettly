// <copyright file="ReviewEmployerDocumentRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    using Vettly.Enums;

    public class ReviewEmployerDocumentRequestDto
    {
        public VerificationStatus Status { get; set; }

        public string? RejectionReason { get; set; }
    }
}
