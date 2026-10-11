// <copyright file="VerifyWorkerSelfieRequest.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    public sealed class VerifyWorkerSelfieRequest
    {
        public int ProfileId { get; set; }

        public string SelfieBase64 { get; set; } = string.Empty;
    }
}
