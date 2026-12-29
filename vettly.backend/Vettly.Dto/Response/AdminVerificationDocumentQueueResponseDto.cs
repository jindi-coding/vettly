// <copyright file="AdminVerificationDocumentQueueResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Paginated admin verification document queue response.
    /// </summary>
    public class AdminVerificationDocumentQueueResponseDto
    {
        public IReadOnlyList<AdminVerificationDocumentQueueItemDto> Data { get; set; } = [];

        public int Page { get; set; }

        public int PageSize { get; set; }

        public int Total { get; set; }
    }
}
