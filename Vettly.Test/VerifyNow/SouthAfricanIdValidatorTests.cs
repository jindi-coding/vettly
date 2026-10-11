// <copyright file="SouthAfricanIdValidatorTests.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Test.VerifyNow
{
    using Vettly.Service;

    /// <summary>Covers local South African ID number validation: checksum, date of birth, gender, citizenship digit parsing, and input normalization.</summary>
    public class SouthAfricanIdValidatorTests
    {
        /// <summary>Verifies that a valid South African ID number produces a structured result with date of birth, gender, and citizenship.</summary>
        [Fact]
        public void Validate_ReturnsStructuredResult_ForValidSouthAfricanId()
        {
            var validator = new SouthAfricanIdValidator();

            var result = validator.Validate("8001015009087");

            Assert.True(result.IsValid);
            Assert.Equal("8001015009087", result.NormalizedIdNumber);
            Assert.Equal(new DateTime(1980, 1, 1), result.DateOfBirth);
            Assert.Equal("Male", result.Gender);
            Assert.Equal("SouthAfricanCitizen", result.Citizenship);
            Assert.Empty(result.Errors);
        }

        /// <summary>Verifies that IDs with a bad checksum, invalid birth date, invalid citizenship digit, or wrong length are rejected locally before any provider call is made.</summary>
        /// <param name="idNumber">The ID number to validate.</param>
        /// <param name="expectedError">A substring expected to appear in the resulting error message.</param>
        [Theory]
        [InlineData("8001015009088", "checksum")]
        [InlineData("8013015009084", "birth date")]
        [InlineData("8001015009285", "citizenship")]
        [InlineData("123", "13 digits")]
        public void Validate_RejectsInvalidSouthAfricanId_BeforeProviderCalls(string idNumber, string expectedError)
        {
            var validator = new SouthAfricanIdValidator();

            var result = validator.Validate(idNumber);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, error => error.Contains(expectedError, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>Verifies that whitespace within an ID number is stripped when normalizing.</summary>
        [Fact]
        public void Validate_NormalizesDigits()
        {
            var validator = new SouthAfricanIdValidator();

            var result = validator.Validate("800101 5009 087");

            Assert.True(result.IsValid);
            Assert.Equal("8001015009087", result.NormalizedIdNumber);
        }
    }
}
