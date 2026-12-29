// <copyright file="RequestProfileDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    /// <summary>
    /// Request payload for creating or updating a user profile.
    /// </summary>
    public class RequestProfileDto
    {
        /// <summary>Gets or sets the identifier of the user's nationality country.</summary>
        public required int NationalityId { get; set; }

        /// <summary>Gets or sets the user's first name.</summary>
        public required string FirstName { get; set; }

        /// <summary>Gets or sets the user's last name.</summary>
        public required string LastName { get; set; }

        /// <summary>Gets or sets the user's South African identity number, if applicable.</summary>
        public string IdentityNumber { get; set; } = string.Empty;

        /// <summary>Gets or sets the user's passport number, if applicable.</summary>
        public string PassportNumber { get; set; } = string.Empty;

        /// <summary>Gets or sets the Google ID token used for identity verification.</summary>
        public required string IdToken { get; set; }
    }
}
