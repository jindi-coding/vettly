// <copyright file="ISouthAfricanIdValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    public interface ISouthAfricanIdValidator
    {
        SouthAfricanIdValidationResult Validate(string? idNumber);
    }

    public sealed record SouthAfricanIdValidationResult(
        bool IsValid,
        string NormalizedIdNumber,
        DateTime? DateOfBirth,
        string Gender,
        string Citizenship,
        IReadOnlyList<string> Errors);
}
