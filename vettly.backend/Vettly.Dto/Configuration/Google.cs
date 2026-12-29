// <copyright file="Google.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Configuration
{
    /// <summary>
    /// Represents configuration settings for Google services, including the client identifier, API key, and Maps API
    /// endpoint.
    /// </summary>
    /// <remarks>Intended as a simple configuration DTO that can be bound from a configuration source;
    /// properties default to empty strings.</remarks>
    public class Google
    {
        /// <summary>
        /// Gets or sets the client identifier.
        /// </summary>
        /// <remarks>Defaults to an empty string.</remarks>
        public string ClientId { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the key that identifies the instance.
        /// </summary>
        /// <remarks>Never null; defaults to an empty string.</remarks>
        public string Key { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets maps service API key or endpoint used by the application.
        /// </summary>
        /// <remarks>Typically contains an API key or URL required by external mapping providers; defaults
        /// to an empty string.</remarks>
        public string MapsApi { get; set; } = string.Empty;
    }
}
