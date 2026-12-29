// <copyright file="RegisterIndividualEmployerWithPasswordRequest.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    /// <summary>
    /// Request payload for registering an individual employer with an email and password.
    /// </summary>
    public class RegisterIndividualEmployerWithPasswordRequest
    {
        /// <summary>Gets or sets the employer's first name.</summary>
        public required string FirstName { get; set; }

        /// <summary>Gets or sets the employer's last name.</summary>
        public required string LastName { get; set; }

        /// <summary>Gets or sets the employer's email address.</summary>
        public required string Email { get; set; }

        /// <summary>Gets or sets the employer's password.</summary>
        public required string Password { get; set; }

        /// <summary>Gets or sets the password confirmation.</summary>
        public required string ConfirmPassword { get; set; }

        /// <summary>Gets or sets the optional phone number.</summary>
        public string? PhoneNumber { get; set; }
    }
}
