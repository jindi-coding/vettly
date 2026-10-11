// <copyright file="RequestGoogleAuthDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    using Vettly.Enums;

    /// <summary>
    /// Request payload for authenticating via a Google ID token.
    /// </summary>
    public class RequestGoogleAuthDto
    {
        /// <summary>Gets or sets the Google ID token obtained from the client-side sign-in flow.</summary>
        public required string IdToken { get; set; }

        /// <summary>Gets or sets the user type the caller intends to register or sign in as.</summary>
        public required UserType UserType { get; set; }
    }
}
