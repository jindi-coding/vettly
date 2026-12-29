// <copyright file="IWorkerProfileService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;

    /// <summary>
    /// Application service for worker profile onboarding operations.
    /// </summary>
    public interface IWorkerProfileService
    {
        /// <summary>
        /// Returns the full profile for the currently authenticated worker.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The worker's profile response, or a not-found error if none exists.</returns>
        Task<ResponseDto<WorkerProfileResponseDto>> GetProfile(CancellationToken cancellationToken = default);

        /// <summary>
        /// Saves the worker's personal profile details and advances the onboarding state.
        /// </summary>
        /// <param name="model">Personal profile fields to save.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated onboarding response.</returns>
        Task<ResponseDto<WorkerOnboardingResponseDto>> SaveProfile(WorkerProfileSetupRequestDto model, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns the worker's current address record.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The worker's address response, or a not-found error if none exists.</returns>
        Task<ResponseDto<WorkerAddressResponseDto>> GetAddress(CancellationToken cancellationToken = default);

        /// <summary>
        /// Creates or updates the worker's address and advances the onboarding state.
        /// </summary>
        /// <param name="model">Address fields to save.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated onboarding response.</returns>
        Task<ResponseDto<WorkerOnboardingResponseDto>> AddOrUpdateAddress(WorkerAddressSetupRequestDto model, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns the required information fields for the authenticated worker's occupation(s).
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Required information fields and their current values.</returns>
        Task<ResponseDto<WorkerRequiredInformationResponseDto>> GetRequiredInformation(CancellationToken cancellationToken = default);

        /// <summary>
        /// Saves occupation-specific required information and advances the onboarding state.
        /// </summary>
        /// <param name="model">The required information fields to save.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated onboarding response.</returns>
        Task<ResponseDto<WorkerOnboardingResponseDto>> SaveRequiredInformation(WorkerRequiredInformationRequestDto model, CancellationToken cancellationToken = default);

        /// <summary>
        /// Submits the worker's completed profile for admin verification.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated onboarding response with the submission confirmation.</returns>
        Task<ResponseDto<WorkerOnboardingResponseDto>> SubmitForOnboarding(CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns the authenticated worker's current onboarding progress including completeness and step status.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Onboarding progress including percentage complete and the current step.</returns>
        Task<ResponseDto<WorkerOnboardingProgressDto>> GetOnboardingProgress(CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns the authenticated worker's current marketplace demand score.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The highest current demand score across the worker's selected occupations.</returns>
        Task<ResponseDto<WorkerDemandScoreResponseDto>> GetDemandScore(CancellationToken cancellationToken = default);
    }
}
