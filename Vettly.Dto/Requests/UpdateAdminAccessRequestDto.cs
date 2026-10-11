// <copyright file="UpdateAdminAccessRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    /// <summary>
    /// Request payload for updating the role of an existing admin user.
    /// </summary>
    public class UpdateAdminAccessRequestDto
    {
        /// <summary>Gets or sets the new role to assign to the admin (e.g., "Reviewer", "SuperAdmin").</summary>
        public required string Role { get; set; }
    }
}
