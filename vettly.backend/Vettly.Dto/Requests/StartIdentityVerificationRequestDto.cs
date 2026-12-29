// <copyright file="StartIdentityVerificationRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    using Vettly.Enums;

    public class StartIdentityVerificationRequestDto
    {
        public VerificationSubjectType SubjectType { get; set; }

        public int SubjectId { get; set; }

        public bool IncludeSelfieVerification { get; set; }

        public bool IncludeAmlScreening { get; set; }
    }
}
