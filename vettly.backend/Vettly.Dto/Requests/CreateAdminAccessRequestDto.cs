// <copyright file="CreateAdminAccessRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    /// <summary>
    /// Request payload for granting admin access to a new user by email.
    /// </summary>
    public class CreateAdminAccessRequestDto
    {
        /// <summary>Gets or sets the email address of the user to be granted admin access.</summary>
        public required string Email { get; set; }

        /// <summary>Gets or sets the admin role to assign (e.g., "SuperAdmin", "Reviewer").</summary>
        public required string Role { get; set; }
    }
}
