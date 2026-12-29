// <copyright file="CurrentUserResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Authenticated user details returned without issuing new tokens.
    /// </summary>
    public class CurrentUserResponseDto
    {
        /// <summary>Gets or sets the unique identifier of the authenticated user.</summary>
        public required string Id { get; set; }

        /// <summary>Gets or sets the authenticated user's email address.</summary>
        public required string Email { get; set; }

        /// <summary>Gets or sets the display name shown in the UI.</summary>
        public required string Name { get; set; }

        /// <summary>Gets or sets the user's frontend role keys.</summary>
        public required List<string> Roles { get; set; }
    }
}
