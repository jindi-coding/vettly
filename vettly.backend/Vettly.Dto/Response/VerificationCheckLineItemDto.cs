// <copyright file="VerificationCheckLineItemDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    using Vettly.Enums;

    /// <summary>
    /// A single check line on the verification pricing breakdown.
    /// </summary>
    public class VerificationCheckLineItemDto
    {
        public VerificationCheckType CheckType { get; set; }

        /// <summary>Human-readable label shown in the worker UI.</summary>
        public string Label { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public bool IsRequired { get; set; }
    }
}
