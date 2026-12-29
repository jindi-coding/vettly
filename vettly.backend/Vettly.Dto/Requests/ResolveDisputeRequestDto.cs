// <copyright file="ResolveDisputeRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    /// <summary>
    /// Admin payload to resolve a review dispute.
    /// </summary>
    public class ResolveDisputeRequestDto
    {
        public string Decision { get; set; } = string.Empty;

        public string? AdminNotes { get; set; }

        public bool RemoveReview { get; set; }
    }
}
