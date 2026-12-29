// <copyright file="LoginWithPasswordRequest.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    /// <summary>
    /// Request payload for email and password authentication.
    /// </summary>
    public class LoginWithPasswordRequest
    {
        /// <summary>Gets or sets the user's email address.</summary>
        public required string Email { get; set; }

        /// <summary>Gets or sets the user's password.</summary>
        public required string Password { get; set; }
    }
}
