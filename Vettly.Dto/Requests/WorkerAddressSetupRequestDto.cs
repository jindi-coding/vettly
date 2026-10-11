// <copyright file="WorkerAddressSetupRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    using Vettly.Enums;

    /// <summary>
    /// Request used to add or update a worker onboarding address.
    /// </summary>
    public class WorkerAddressSetupRequestDto
    {
        public required decimal Latitude { get; set; }

        public required decimal Longitude { get; set; }

        public required string Location { get; set; }

        public string City { get; set; } = string.Empty;

        public string Province { get; set; } = string.Empty;

        public required AddressType AddressType { get; set; }
    }
}
