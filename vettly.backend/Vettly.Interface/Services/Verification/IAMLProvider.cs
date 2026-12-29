// <copyright file="IAMLProvider.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services.Verification
{
    public interface IAMLProvider : IVerificationProvider
    {
        Task<VerificationCheckResult> RunAmlScreeningAsync(VerificationCheckRequest request, CancellationToken cancellationToken = default);
    }
}
