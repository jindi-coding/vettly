// <copyright file="WorkerProfileResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Core worker profile data returned during onboarding or profile retrieval.
    /// </summary>
    public class WorkerProfileResponseDto
    {
        /// <summary>Gets or sets the identifier of the worker's nationality country.</summary>
        public int NationalityId { get; set; }

        /// <summary>Gets or sets the country where the worker currently lives.</summary>
        public int CurrentCountryId { get; set; }

        /// <summary>Gets or sets the country where the worker wants to work.</summary>
        public int WorkCountryId { get; set; }

        /// <summary>Gets or sets a value indicating whether the worker has a South African identity number.</summary>
        public bool HasSouthAfricanId { get; set; }

        /// <summary>Gets or sets the worker's first name.</summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>Gets or sets the worker's last name.</summary>
        public string LastName { get; set; } = string.Empty;

        /// <summary>Gets or sets the worker's contact phone number.</summary>
        public string PhoneNumber { get; set; } = string.Empty;

        /// <summary>Gets or sets the worker's South African identity number, if provided.</summary>
        public string IdentityNumber { get; set; } = string.Empty;

        /// <summary>Gets or sets the worker's passport number, if provided.</summary>
        public string PassportNumber { get; set; } = string.Empty;

        /// <summary>Gets or sets the number of years of professional experience the worker has.</summary>
        public int YearsExperience { get; set; }

        /// <summary>Gets or sets a value indicating whether the worker is currently available for hire.</summary>
        public bool IsAvailable { get; set; }
    }
}
