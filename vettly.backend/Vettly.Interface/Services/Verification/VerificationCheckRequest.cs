// <copyright file="VerificationCheckRequest.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services.Verification
{
    /// <summary>
    /// Request passed to any verification provider check.
    /// </summary>
    public record VerificationCheckRequest(
        string WorkerProfileId,
        string FirstName,
        string LastName,
        string IdNumber,
        string? PassportNumber,
        string ConsentReference);
}
