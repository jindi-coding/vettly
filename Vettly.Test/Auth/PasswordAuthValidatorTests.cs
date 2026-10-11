// <copyright file="PasswordAuthValidatorTests.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Test.Auth
{
    using Vettly.Dto.Requests;
    using Vettly.Validations.Requests;

    /// <summary>Covers validation for password-based worker/employer registration and login requests.</summary>
    public class PasswordAuthValidatorTests
    {
        /// <summary>Verifies that a valid worker password registration request passes validation.</summary>
        [Fact]
        public void RegisterWorkerValidator_AcceptsValidPasswordRegistration()
        {
            var validator = new RegisterWorkerWithPasswordRequestValidator();

            var result = validator.Validate(new RegisterWorkerWithPasswordRequest
            {
                FirstName = "Sam",
                LastName = "Worker",
                Email = "sam.worker@example.com",
                Password = "Password123",
                ConfirmPassword = "Password123",
                PhoneNumber = "0821234567",
            });

            Assert.True(result.IsValid);
        }

        /// <summary>Verifies that a mismatched password confirmation fails validation for an individual employer registration request.</summary>
        [Fact]
        public void RegisterEmployerValidator_RejectsMismatchedPasswordConfirmation()
        {
            var validator = new RegisterIndividualEmployerWithPasswordRequestValidator();

            var result = validator.Validate(new RegisterIndividualEmployerWithPasswordRequest
            {
                FirstName = "Alex",
                LastName = "Employer",
                Email = "alex.employer@example.com",
                Password = "Password123",
                ConfirmPassword = "Password124",
            });

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, error => error.PropertyName == nameof(RegisterIndividualEmployerWithPasswordRequest.ConfirmPassword));
        }

        /// <summary>Verifies that an invalid email format and an empty password both fail validation for a password login request.</summary>
        [Fact]
        public void LoginValidator_RequiresValidEmailAndPassword()
        {
            var validator = new LoginWithPasswordRequestValidator();

            var result = validator.Validate(new LoginWithPasswordRequest
            {
                Email = "not-an-email",
                Password = string.Empty,
            });

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, error => error.PropertyName == nameof(LoginWithPasswordRequest.Email));
            Assert.Contains(result.Errors, error => error.PropertyName == nameof(LoginWithPasswordRequest.Password));
        }
    }
}
