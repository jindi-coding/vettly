// <copyright file="ResponseProfileDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    using Vettly.Enums;

    /// <summary>
    /// Profile response returned to the authenticated user after profile retrieval or update.
    /// </summary>
    public class ResponseProfileDto
    {
        /// <summary>Gets or sets the user's nationality name.</summary>
        public required string Nationality { get; set; }

        /// <summary>Gets or sets the user's first name.</summary>
        public required string FirstName { get; set; }

        /// <summary>Gets or sets the user's last name.</summary>
        public required string LastName { get; set; }

        /// <summary>Gets or sets the user's South African identity number, if provided.</summary>
        public string IdentityNumber { get; set; } = string.Empty;

        /// <summary>Gets or sets the user's passport number, if provided.</summary>
        public string PassportNumber { get; set; } = string.Empty;

        /// <summary>Gets or sets a value indicating whether the profile is visible in marketplace searches.</summary>
        public bool IsVisible { get; set; }

        /// <summary>Gets or sets the current lifecycle status of the profile.</summary>
        public ProfileStatus Status { get; set; }
    }
}
