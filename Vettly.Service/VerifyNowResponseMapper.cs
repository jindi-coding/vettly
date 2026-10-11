// <copyright file="VerifyNowResponseMapper.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using Vettly.Entities;
    using Vettly.Enums;
    using Vettly.Interface.Services.Verification;

    internal static class VerifyNowResponseMapper
    {
        public static void ApplyProviderResult(
            VerificationRequestEntity verificationRequest,
            VerificationProviderResult result,
            bool uncertainResultsRequireManualReview = true)
        {
            verificationRequest.ProviderHttpStatusCode = result.HttpStatusCode;
            verificationRequest.ProviderRequestId = result.RequestId;
            verificationRequest.ProviderTransactionId = result.TransactionId;
            verificationRequest.ProviderReferenceId = result.TransactionId ?? result.RequestId;
            verificationRequest.ProviderStatus = result.Status;
            verificationRequest.ResponseJson = result.RawJson;
            verificationRequest.ConfidenceScore = result.ConfidenceScore;
            verificationRequest.ProviderRemainingCredits = result.RemainingCredits;
            verificationRequest.SummaryResult = result.Message;
            verificationRequest.FailureReason = result.Success ? null : result.Message;

            verificationRequest.Status = MapStatus(result, uncertainResultsRequireManualReview);

            if (verificationRequest.Status == VerificationStatus.Verified)
            {
                verificationRequest.VerifiedAt = DateTime.UtcNow;
                verificationRequest.CompletedAt = verificationRequest.VerifiedAt;
                return;
            }

            if (verificationRequest.Status != VerificationStatus.Processing)
            {
                verificationRequest.CompletedAt = DateTime.UtcNow;
            }
        }

        private static VerificationStatus MapStatus(
            VerificationProviderResult result,
            bool uncertainResultsRequireManualReview)
        {
            if (result.Success)
            {
                return uncertainResultsRequireManualReview &&
                    result.ConfidenceScore.HasValue &&
                    result.ConfidenceScore.Value < 80m
                        ? VerificationStatus.RequiresManualReview
                        : VerificationStatus.Verified;
            }

            return result.HttpStatusCode switch
            {
                400 => VerificationStatus.Failed,
                401 => VerificationStatus.ProviderUnavailable,
                402 => VerificationStatus.ProviderUnavailable,
                409 => VerificationStatus.RequiresManualReview,
                429 => VerificationStatus.ProviderUnavailable,
                500 => VerificationStatus.ProviderUnavailable,
                _ when result.IsTemporaryFailure => VerificationStatus.ProviderUnavailable,
                _ => VerificationStatus.Failed,
            };
        }
    }
}
