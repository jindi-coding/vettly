// <copyright file="SmileIdIdentityVerificationProvider.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using Vettly.Enums;
    using Vettly.Interface.Services.Verification;

    internal class SmileIdIdentityVerificationProvider : IIdentityVerificationProvider, IAMLProvider
    {
        public string ProviderName => "SmileId";

        public IReadOnlyCollection<VerificationCheckType> SupportedCheckTypes { get; } =
        [
            VerificationCheckType.Identity,
            VerificationCheckType.AmlPepScreening,
        ];

        public Task<VerificationCheckResult> VerifyIdentityAsync(VerificationCheckRequest request, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new VerificationCheckResult(
                false,
                $"smileid-disabled-{Guid.NewGuid():N}",
                "Smile ID is not configured.",
                "Smile ID adapter is registered behind IIdentityVerificationProvider; provider credentials/client implementation are required before live checks."));
        }

        public Task<VerificationCheckResult> RunAmlScreeningAsync(VerificationCheckRequest request, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new VerificationCheckResult(
                false,
                $"smileid-aml-disabled-{Guid.NewGuid():N}",
                "Smile ID AML screening is not configured.",
                "AML screening is optional and remains provider-abstracted."));
        }
    }
}
