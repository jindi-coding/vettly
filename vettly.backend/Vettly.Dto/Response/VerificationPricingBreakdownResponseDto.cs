// <copyright file="VerificationPricingBreakdownResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    using Vettly.Enums;

    /// <summary>
    /// Itemised verification pricing shown to the worker before they initiate payment.
    /// </summary>
    public class VerificationPricingBreakdownResponseDto
    {
        /// <summary>The occupation this pricing applies to.</summary>
        public string OccupationName { get; set; } = string.Empty;

        /// <summary>The occupation pricing record ID, passed back to the payment endpoint.</summary>
        public int OccupationPricingId { get; set; }

        /// <summary>Base fee charged for every worker in this occupation, in ZAR.</summary>
        public decimal BaseVerificationFee { get; set; }

        /// <summary>Individual automated checks and their fees.</summary>
        public List<VerificationCheckLineItemDto> Checks { get; set; } = [];

        /// <summary>Sum of BaseVerificationFee and all required check fees, in ZAR.</summary>
        public decimal TotalAmount { get; set; }

        public string Currency { get; set; } = "ZAR";
    }
}
