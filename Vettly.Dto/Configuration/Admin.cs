// <copyright file="Admin.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Configuration
{
    /// <summary>
    /// Configuration settings for bootstrapping the admin system.
    /// </summary>
    public class Admin
    {
        /// <summary>Gets or sets the email addresses seeded as initial admin users on first startup.</summary>
        public IReadOnlyCollection<string> BootstrapEmails { get; set; } = [];
    }
}
