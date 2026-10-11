// <copyright file="IVerifyNowClient.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services.Verification
{
    public interface IVerifyNowClient
    {
        Task<VerificationProviderResult> VerifySaIdAsync(string idNumber, string idempotencyKey, CancellationToken cancellationToken = default);

        Task<VerificationProviderResult> VerifyAliveDeathStatusAsync(string idNumber, string idempotencyKey, CancellationToken cancellationToken = default);

        /// <summary>
        /// Runs identity matching and alive/deceased status in a single <c>home_affairs_real_time_idv</c> provider call.
        /// This is the only supported way to obtain the Home Affairs alive/deceased fact: it must not be preceded or
        /// followed by a separate <c>said_verification</c> call for the same check.
        /// </summary>
        Task<VerificationProviderResult> VerifyIdentityAndAliveAsync(string idNumber, string idempotencyKey, CancellationToken cancellationToken = default);

        Task<VerificationProviderResult> GetHomeAffairsIdPhotoAsync(string idNumber, string idempotencyKey, CancellationToken cancellationToken = default);

        Task<VerificationProviderResult> VerifyIdDocumentAsync(
            string documentType,
            string issuingCountry,
            string frontImageBase64,
            string? backImageBase64,
            string idempotencyKey,
            CancellationToken cancellationToken = default);

        Task<VerificationProviderResult> VerifyFaceMatchHomeAffairsAsync(
            string idNumber,
            string selfieImageBase64,
            string idempotencyKey,
            CancellationToken cancellationToken = default);

        Task<VerificationProviderResult> VerifyFaceMatchStandardAsync(
            string selfieImageBase64,
            string referenceImageBase64,
            string idempotencyKey,
            CancellationToken cancellationToken = default);

        Task<VerificationProviderResult> VerifyFaceMatchVerifiedAsync(
            string idNumber,
            string selfieImageBase64,
            string referenceImageBase64,
            string idempotencyKey,
            CancellationToken cancellationToken = default);

        Task<VerificationProviderResult> VerifyPassiveLivenessAsync(
            string imageBase64,
            string idempotencyKey,
            CancellationToken cancellationToken = default);

        Task<VerificationProviderResult> VerifyCipcCompanyMatchAsync(
            string registrationNumber,
            string? vatNumber,
            string? solePropIdNumber,
            string idempotencyKey,
            CancellationToken cancellationToken = default);

        Task<VerificationProviderResult> RunAmlScreeningAsync(
            string name,
            int entity,
            string country,
            string dataset,
            string idempotencyKey,
            CancellationToken cancellationToken = default);

        Task<VerificationProviderResult> VerifyBankAccountAsync(
            string type,
            string? firstName,
            string surname,
            string identityNumber,
            string identityType,
            string bankAccountNumber,
            string bankBranchCode,
            string bankAccountType,
            string idempotencyKey,
            CancellationToken cancellationToken = default);

        Task<VerificationProviderResult> VerifyVehicleLookupAsync(
            string? registrationNumber,
            string? vin,
            string idempotencyKey,
            CancellationToken cancellationToken = default);
    }
}
