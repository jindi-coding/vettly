// <copyright file="ProvinceLookupDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Lookup entry representing a South African province for address and search filtering.
    /// </summary>
    public class ProvinceLookupDto
    {
        /// <summary>Gets or sets the unique province identifier.</summary>
        public required int Id { get; set; }

        /// <summary>Gets or sets the short province code (e.g., "GP" for Gauteng).</summary>
        public required string Code { get; set; }

        /// <summary>Gets or sets the full province name.</summary>
        public required string Name { get; set; }
    }
}
