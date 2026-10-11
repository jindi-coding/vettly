// <copyright file="AdminPaymentRetryQueueResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Paginated admin payment retry queue response.
    /// </summary>
    public class AdminPaymentRetryQueueResponseDto
    {
        public IReadOnlyList<AdminPaymentRetryItemDto> Data { get; set; } = [];

        public int Page { get; set; }

        public int PageSize { get; set; }

        public int Total { get; set; }
    }
}
