// <copyright file="UnlockWorkerProfileRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests.Billing
{
    /// <summary>
    /// Request to unlock a worker profile using the employer's existing unlock credits.
    /// </summary>
    public class UnlockWorkerProfileRequestDto
    {
        public required int WorkerProfileId { get; set; }

        public required int ProfileOccupationId { get; set; }
    }
}
