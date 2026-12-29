// <copyright file="JWT.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Configuration
{
    /// <summary>
    /// Configuration options for JSON Web Token (JWT) generation and validation.
    /// </summary>
    /// <remarks>Keep the Secret confidential and use a secure key management mechanism. Issuer and Audience
    /// are used during token validation.</remarks>
    public class JWT
    {
        /// <summary>
        /// Gets or sets secret used for authentication or cryptographic operations; contains sensitive data.
        /// </summary>
        /// <remarks>Treat as sensitive: do not commit to source control, print, or log. Store and
        /// retrieve via a secure secret store (for example, Azure Key Vault, user secrets, or environment variables)
        /// and ensure protection in transit and at rest.</remarks>
        public string Secret { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the issuing authority for a token, certificate, or claim.
        /// </summary>
        /// <remarks>Typically a URI, name, or identifier for the authority that issued the token or
        /// credential. May be empty if unspecified.</remarks>
        public string Issuer { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the intended audience identifier used to validate recipients.
        /// </summary>
        /// <remarks>Typically a URI or name that identifies the allowed recipient(s) of issued tokens;
        /// used during validation to ensure the token is targeted at the expected audience.</remarks>
        public string Audience { get; set; } = string.Empty;

        /// <summary>Gets or sets the lifetime of issued access tokens in minutes.</summary>
        public int AccessTokenMinutes { get; set; } = 120;

        /// <summary>Gets or sets the lifetime of issued refresh tokens in days.</summary>
        public int RefreshTokenDays { get; set; } = 30;
    }
}
