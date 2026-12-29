// <copyright file="HireRequestDecisionDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    /// <summary>
    /// Worker decision for a submitted hire request.
    /// </summary>
    public class HireRequestDecisionDto
    {
        public string Reason { get; set; } = string.Empty;

        public string Notes { get; set; } = string.Empty;
    }
}
