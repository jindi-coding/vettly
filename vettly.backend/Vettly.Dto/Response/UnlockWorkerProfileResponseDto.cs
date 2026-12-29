// <copyright file="UnlockWorkerProfileResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Result returned after an employer successfully unlocks a worker's full profile.
    /// </summary>
    public class UnlockWorkerProfileResponseDto
    {
        /// <summary>Gets or sets the string identifier of the unlocked worker profile.</summary>
        public string WorkerProfileId { get; set; } = string.Empty;

        /// <summary>Gets or sets a value indicating whether the profile is now unlocked.</summary>
        public bool IsUnlocked { get; set; }

        /// <summary>Gets or sets the UTC date and time when the profile was unlocked.</summary>
        public DateTime UnlockedAt { get; set; }
    }
}
