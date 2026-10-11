// <copyright file="SendHireRequestRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    /// <summary>
    /// Employer request to send a hire request to an unlocked worker.
    /// </summary>
    public class SendHireRequestRequestDto
    {
        /// <summary>Gets or sets the personal message included in the hire request.</summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>Gets or sets the job title or role being offered.</summary>
        public string JobTitle { get; set; } = string.Empty;

        /// <summary>Gets or sets the proposed engagement start date.</summary>
        public DateTime? StartDate { get; set; }
    }
}
