// <copyright file="UnlockProfileResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response.Billing
{
    /// <summary>
    /// Result returned after an employer successfully unlocks a worker profile using credits.
    /// </summary>
    public class UnlockProfileResponseDto
    {
        public int ProfileUnlockId { get; set; }

        public int WorkerProfileId { get; set; }

        public string WorkerName { get; set; } = string.Empty;

        public int CreditsConsumed { get; set; }

        public int RemainingCredits { get; set; }

        public DateTime UnlockedAt { get; set; }

        public DateTime ExpiresAt { get; set; }
    }
}
