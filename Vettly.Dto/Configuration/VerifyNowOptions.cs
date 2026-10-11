// <copyright file="VerifyNowOptions.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Configuration
{
    public sealed class VerifyNowOptions
    {
        public string BaseUrl { get; set; } = "https://www.verifynow.co.za/api/external";

        public string ApiKey { get; set; } = string.Empty;

        public string Mode { get; set; } = "sandbox";

        public int TimeoutSeconds { get; set; } = 60;

        public int StaleProcessingMinutes { get; set; } = 30;
    }
}
