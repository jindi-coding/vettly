// <copyright file="RevokeAdminAccessRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    /// <summary>
    /// Request payload for revoking admin access from a user.
    /// </summary>
    public class RevokeAdminAccessRequestDto
    {
        /// <summary>Gets or sets the reason for revoking the admin access, recorded in the audit log.</summary>
        public required string Reason { get; set; }
    }
}
