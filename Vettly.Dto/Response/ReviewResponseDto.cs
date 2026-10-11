// <copyright file="ReviewResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Written review text attached to a rating.
    /// </summary>
    public class ReviewResponseDto
    {
        public int ReviewId { get; set; }

        public string? Title { get; set; }

        public string Comment { get; set; } = string.Empty;

        public bool IsPublic { get; set; }

        public string ModerationStatus { get; set; } = string.Empty;
    }
}
