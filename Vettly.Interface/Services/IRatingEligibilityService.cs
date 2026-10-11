// <copyright file="IRatingEligibilityService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Dto;
    using Vettly.Dto.Response;

    /// <summary>
    /// Determines whether the authenticated user may submit a rating for a hire engagement.
    /// </summary>
    public interface IRatingEligibilityService
    {
        /// <summary>
        /// Returns the rating eligibility status for the current user on the given hire request.
        /// </summary>
        /// <param name="hireRequestId">The hire request to evaluate eligibility against.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Eligibility result including direction and reason; never null.</returns>
        Task<ResponseDto<RatingEligibilityResponseDto>> GetEligibilityAsync(int hireRequestId, CancellationToken cancellationToken = default);
    }
}
