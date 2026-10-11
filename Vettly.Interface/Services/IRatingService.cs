// <copyright file="IRatingService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;

    /// <summary>
    /// Manages submission and retrieval of ratings between employers and workers.
    /// </summary>
    public interface IRatingService
    {
        /// <summary>
        /// Submits a new rating from the authenticated user for a completed hire engagement.
        /// </summary>
        /// <param name="request">Rating payload including criteria scores and written review.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The created rating record.</returns>
        /// <exception cref="UnauthorizedAccessException">When the caller is not a participant in the hire request.</exception>
        Task<ResponseDto<RatingResponseDto>> SubmitRatingAsync(SubmitRatingRequestDto request, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns all ratings linked to the given hire request.
        /// </summary>
        /// <param name="hireRequestId">The hire request whose ratings to retrieve.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>List of rating records; empty list if none exist.</returns>
        Task<ResponseDto<List<RatingResponseDto>>> GetRatingsByHireRequestAsync(int hireRequestId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns all public ratings received by a worker profile.
        /// </summary>
        /// <param name="workerProfileId">The worker profile whose ratings to retrieve.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>List of visible rating records for the worker.</returns>
        Task<ResponseDto<List<RatingResponseDto>>> GetWorkerRatingsAsync(int workerProfileId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns all ratings received by the currently authenticated worker. Returns an empty list when none exist.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>List of visible rating records; never returns not-found.</returns>
        Task<ResponseDto<List<RatingResponseDto>>> GetMyWorkerRatingsAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns all public ratings received by an employer profile.
        /// </summary>
        /// <param name="employerProfileId">The employer profile whose ratings to retrieve.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>List of visible rating records for the employer.</returns>
        Task<ResponseDto<List<RatingResponseDto>>> GetEmployerRatingsAsync(int employerProfileId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns all ratings received by the currently authenticated employer. Returns an empty list when none exist.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>List of visible rating records; never returns not-found.</returns>
        Task<ResponseDto<List<RatingResponseDto>>> GetMyEmployerRatingsAsync(CancellationToken cancellationToken = default);
    }
}
