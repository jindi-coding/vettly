// <copyright file="PaymentWebhookRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    /// <summary>
    /// Raw payment webhook payload and selected headers required for validation.
    /// </summary>
    public class PaymentWebhookRequestDto
    {
        public string Provider { get; set; } = string.Empty;

        public string Payload { get; set; } = string.Empty;

        public string Signature { get; set; } = string.Empty;

        public string EventId { get; set; } = string.Empty;
    }
}
