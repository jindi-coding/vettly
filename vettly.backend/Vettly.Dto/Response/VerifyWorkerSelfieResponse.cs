// <copyright file="VerifyWorkerSelfieResponse.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    public sealed class VerifyWorkerSelfieResponse
    {
        public int VerificationRequestId { get; set; }

        public string Status { get; set; } = string.Empty;

        public string? Message { get; set; }

        public bool UsedCachedResult { get; set; }
    }
}
