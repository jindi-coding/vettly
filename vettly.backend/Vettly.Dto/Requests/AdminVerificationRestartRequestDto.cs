// <copyright file="AdminVerificationRestartRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    public sealed class AdminVerificationRestartRequestDto
    {
        public string Reason { get; set; } = string.Empty;

        public bool InputDataChanged { get; set; }

        public bool StartFreshPaidAttempt { get; set; }
    }
}
