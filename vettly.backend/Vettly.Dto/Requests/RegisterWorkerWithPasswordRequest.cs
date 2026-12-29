// <copyright file="RegisterWorkerWithPasswordRequest.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    /// <summary>
    /// Request payload for registering a worker with an email and password.
    /// </summary>
    public class RegisterWorkerWithPasswordRequest
    {
        /// <summary>Gets or sets the worker's first name.</summary>
        public required string FirstName { get; set; }

        /// <summary>Gets or sets the worker's last name.</summary>
        public required string LastName { get; set; }

        /// <summary>Gets or sets the worker's email address.</summary>
        public required string Email { get; set; }

        /// <summary>Gets or sets the worker's password.</summary>
        public required string Password { get; set; }

        /// <summary>Gets or sets the password confirmation.</summary>
        public required string ConfirmPassword { get; set; }

        /// <summary>Gets or sets the optional phone number.</summary>
        public string? PhoneNumber { get; set; }
    }
}
