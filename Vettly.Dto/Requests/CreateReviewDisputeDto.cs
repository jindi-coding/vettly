// <copyright file="CreateReviewDisputeDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    /// <summary>
    /// Payload to raise a dispute against an existing rating.
    /// </summary>
    public class CreateReviewDisputeDto
    {
        public int RatingId { get; set; }

        public string Reason { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
    }
}
