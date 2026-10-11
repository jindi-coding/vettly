// <copyright file="VerifyWorkerIdentityRequest.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    public sealed class VerifyWorkerIdentityRequest
    {
        public int ProfileId { get; set; }

        public string IdNumber { get; set; } = string.Empty;

        public string? SelfieReference { get; set; }
    }
}
