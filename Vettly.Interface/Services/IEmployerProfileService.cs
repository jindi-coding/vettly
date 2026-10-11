// <copyright file="IEmployerProfileService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;

    /// <summary>
    /// Manages employer company profile setup and lifecycle progression.
    /// </summary>
    public interface IEmployerProfileService
    {
        /// <summary>
        /// Returns the current employer profile for the authenticated user.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The employer profile response, or a not-found error if no profile exists.</returns>
        Task<ResponseDto<EmployerProfileResponseDto>> GetProfile(CancellationToken cancellationToken = default);

        /// <summary>
        /// Creates or updates the company profile details for the authenticated employer.
        /// </summary>
        /// <param name="model">The company profile fields to save.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated employer profile response.</returns>
        Task<ResponseDto<EmployerProfileResponseDto>> SaveCompanyProfile(EmployerCompanyProfileRequestDto model, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns the onboarding-specific profile view for the authenticated employer.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The onboarding profile response, or a not-found error if no profile exists.</returns>
        Task<ResponseDto<EmployerOnboardingProfileResponseDto>> GetOnboardingProfile(CancellationToken cancellationToken = default);

        /// <summary>
        /// Saves the employer's onboarding profile information and advances the lifecycle state as appropriate.
        /// </summary>
        /// <param name="model">The onboarding profile fields to save.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated onboarding profile response.</returns>
        Task<ResponseDto<EmployerOnboardingProfileResponseDto>> SaveOnboardingProfile(EmployerProfileRequestDto model, CancellationToken cancellationToken = default);
    }
}
