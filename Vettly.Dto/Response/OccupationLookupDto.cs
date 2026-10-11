// <copyright file="OccupationLookupDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Lookup entry representing a single occupation available for worker selection.
    /// </summary>
    public class OccupationLookupDto
    {
        /// <summary>Gets or sets the unique occupation identifier.</summary>
        public required int Id { get; set; }

        /// <summary>Gets or sets the short code identifying the occupation (e.g., "plumber").</summary>
        public string Code { get; set; } = string.Empty;

        /// <summary>Gets or sets the human-readable occupation name.</summary>
        public required string Name { get; set; }

        /// <summary>Gets or sets the optional category identifier that groups this occupation.</summary>
        public int? CategoryId { get; set; }

        /// <summary>Gets or sets the short code of the occupation's parent category.</summary>
        public string CategoryCode { get; set; } = string.Empty;

        /// <summary>Gets or sets the human-readable name of the occupation's parent category.</summary>
        public string CategoryName { get; set; } = string.Empty;

        /// <summary>Gets or sets a short description of what this occupation involves.</summary>
        public string? Description { get; set; }
    }
}
