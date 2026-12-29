// <copyright file="WorkerAddressResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    using Vettly.Enums;

    /// <summary>
    /// Worker address record returned during onboarding or profile retrieval.
    /// </summary>
    public class WorkerAddressResponseDto
    {
        /// <summary>Gets or sets the geographic latitude of the worker's location.</summary>
        public decimal Latitude { get; set; }

        /// <summary>Gets or sets the geographic longitude of the worker's location.</summary>
        public decimal Longitude { get; set; }

        /// <summary>Gets or sets the human-readable address or place name.</summary>
        public string Location { get; set; } = string.Empty;

        /// <summary>Gets or sets the city component of the address.</summary>
        public string City { get; set; } = string.Empty;

        /// <summary>Gets or sets the province or region component of the address.</summary>
        public string Province { get; set; } = string.Empty;

        /// <summary>Gets or sets the classification of this address (e.g., Home, Work).</summary>
        public AddressType AddressType { get; set; }
    }
}
