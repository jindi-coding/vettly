// <copyright file="Cors.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Configuration
{
    /// <summary>
    /// Configuration settings for Cross-Origin Resource Sharing (CORS).
    /// </summary>
    /// <remarks>Specify the origins that are allowed to access resources. When AllowCredentials is true,
    /// wildcard origins are not permitted; provide explicit origins in the form scheme://host[:port]. An empty or
    /// missing AllowedOrigins denies cross-origin requests.</remarks>
    public class Cors
    {
        /// <summary>
        /// Gets or sets the collection of origins allowed for cross-origin requests.
        /// </summary>
        /// <remarks>Each entry must be an absolute origin (scheme://host[:port]), for example
        /// "https://example.com". An empty array indicates no allowed origins.</remarks>
        public string[] AllowedOrigins { get; set; } = [];

        /// <summary>
        /// Gets or sets a value indicating whether user credentials are allowed for cross-origin requests.
        /// </summary>
        /// <remarks>When true, credentials such as cookies and HTTP authentication are included and the
        /// Access-Control-Allow-Credentials response header is set. When false, credentials are excluded.</remarks>
        public bool AllowCredentials { get; set; }
    }
}
