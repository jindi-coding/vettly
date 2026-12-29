// <copyright file="RequestGoogleAuthDtoValidatorTests.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Test.Auth
{
    using Vettly.Dto.Requests;
    using Vettly.Enums;
    using Vettly.Validations.Requests;

    /// <summary>Covers validation of the Google authentication request DTO across worker, admin, and missing-token scenarios.</summary>
    public class RequestGoogleAuthDtoValidatorTests
    {
        private readonly RequestGoogleAuthDtoValidator validator = new();

        /// <summary>Verifies that a Google auth request selecting the worker role passes validation.</summary>
        [Fact]
        public void Validate_WhenWorkerRoleSelected_IsValid()
        {
            var request = new RequestGoogleAuthDto
            {
                IdToken = "google-id-token",
                UserType = UserType.Worker,
            };

            var result = this.validator.Validate(request);

            Assert.True(result.IsValid);
        }

        /// <summary>Verifies that a Google auth request selecting the admin role passes validation.</summary>
        [Fact]
        public void Validate_WhenAdminRoleSelected_IsValid()
        {
            var request = new RequestGoogleAuthDto
            {
                IdToken = "google-id-token",
                UserType = UserType.Admin,
            };

            var result = this.validator.Validate(request);

            Assert.True(result.IsValid);
        }

        /// <summary>Verifies that a Google auth request with an empty ID token fails validation.</summary>
        [Fact]
        public void Validate_WhenIdTokenMissing_IsInvalid()
        {
            var request = new RequestGoogleAuthDto
            {
                IdToken = string.Empty,
                UserType = UserType.Employer,
            };

            var result = this.validator.Validate(request);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, error => error.PropertyName == nameof(RequestGoogleAuthDto.IdToken));
        }
    }
}
