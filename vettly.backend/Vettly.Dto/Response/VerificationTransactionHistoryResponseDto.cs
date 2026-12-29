// <copyright file="VerificationTransactionHistoryResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    public sealed class VerificationTransactionHistoryResponseDto
    {
        public int VerificationRequestId { get; set; }

        public List<VerificationProviderLogResponseDto> ProviderLogs { get; set; } = [];

        public List<VerificationAuditLogResponseDto> AuditLogs { get; set; } = [];
    }
}
