// <copyright file="ProfileUnlockTransactionResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response.Billing
{
    /// <summary>
    /// Record of a single profile unlock credit consumption transaction.
    /// </summary>
    public class ProfileUnlockTransactionResponseDto
    {
        public int Id { get; set; }

        public int WorkerProfileId { get; set; }

        public string WorkerName { get; set; } = string.Empty;

        public int CreditsConsumed { get; set; }

        public DateTime ConsumedAt { get; set; }

        public string? Notes { get; set; }
    }
}
