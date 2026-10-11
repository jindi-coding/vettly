// <copyright file="VerifySubjectSelfieRequest.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    using Vettly.Enums;

    public sealed class VerifySubjectSelfieRequest
    {
        public VerificationSubjectType SubjectType { get; set; }

        public int SubjectId { get; set; }

        public string SelfieBase64 { get; set; } = string.Empty;
    }
}
