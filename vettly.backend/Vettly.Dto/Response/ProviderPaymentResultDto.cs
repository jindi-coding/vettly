// <copyright file="ProviderPaymentResultDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Provider checkout details returned after creating a remote payment session.
    /// </summary>
    public class ProviderPaymentResultDto
    {
        public string ProviderReference { get; set; } = string.Empty;

        public string ProviderTransactionId { get; set; } = string.Empty;

        public string PaymentUrl { get; set; } = string.Empty;

        public string ProviderStatus { get; set; } = string.Empty;
    }
}
