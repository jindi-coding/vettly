// <copyright file="VerifySubjectIdentityRequest.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    using Vettly.Enums;

    public sealed class VerifySubjectIdentityRequest
    {
        public VerificationSubjectType SubjectType { get; set; }

        public int SubjectId { get; set; }

        public string IdNumber { get; set; } = string.Empty;

        public string? SelfieReference { get; set; }
    }
}
