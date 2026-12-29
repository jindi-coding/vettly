// <copyright file="VerifyCompanyRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    public sealed class VerifyCompanyRequestDto
    {
        public int EmployerProfileId { get; set; }

        public string RegistrationNumber { get; set; } = string.Empty;

        public string? VatNumber { get; set; }

        public string? SolePropIdNumber { get; set; }
    }
}
