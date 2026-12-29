// <copyright file="RequestUserDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    using Vettly.Enums;

    /// <summary>
    /// Request payload for authenticating or registering a user via Google ID token.
    /// </summary>
    public class RequestUserDto
    {
        /// <summary>Gets or sets the Google ID token obtained from the client-side sign-in flow.</summary>
        public required string IdToken { get; set; }

        /// <summary>Gets or sets the intended user type (Worker or Employer).</summary>
        public required UserType UserType { get; set; }
    }
}
