// <copyright file="WorkerProfileSetupRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    /// <summary>
    /// Request used to create or update the core worker profile during onboarding.
    /// </summary>
    public class WorkerProfileSetupRequestDto
    {
        public required int NationalityId { get; set; }

        public required int CurrentCountryId { get; set; }

        public required int WorkCountryId { get; set; }

        public bool HasSouthAfricanId { get; set; }

        public required string FirstName { get; set; }

        public required string LastName { get; set; }

        public string PhoneNumber { get; set; } = string.Empty;

        public string IdentityNumber { get; set; } = string.Empty;

        public string PassportNumber { get; set; } = string.Empty;

        public int YearsExperience { get; set; }

        public bool IsAvailable { get; set; }
    }
}
