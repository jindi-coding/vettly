// <copyright file="EmailSettings.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Configuration
{
    public class EmailSettings
    {
        public string ResendApiKey { get; set; } = string.Empty;

        public string FromName { get; set; } = "Vettly";

        public string FromAddress { get; set; } = string.Empty;

        public string FrontendBaseUrl { get; set; } = "http://localhost:3001";
    }
}
