// <copyright file="IBusinessVerificationProvider.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services.Verification
{
    public interface IBusinessVerificationProvider : IVerificationProvider
    {
        Task<VerificationCheckResult> VerifyBusinessAsync(string registrationNumber, string consentReference, CancellationToken cancellationToken = default);
    }
}
