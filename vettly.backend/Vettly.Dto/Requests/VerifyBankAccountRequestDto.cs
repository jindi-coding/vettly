// <copyright file="VerifyBankAccountRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    using Vettly.Enums;

    public sealed class VerifyBankAccountRequestDto
    {
        public VerificationSubjectType SubjectType { get; set; }

        public int SubjectId { get; set; }

        public string Type { get; set; } = "Individual";

        public string? FirstName { get; set; }

        public string Surname { get; set; } = string.Empty;

        public string IdentityNumber { get; set; } = string.Empty;

        public string IdentityType { get; set; } = "IDNumber";

        public string BankAccountNumber { get; set; } = string.Empty;

        public string BankBranchCode { get; set; } = string.Empty;

        public string BankAccountType { get; set; } = "Current";
    }
}
