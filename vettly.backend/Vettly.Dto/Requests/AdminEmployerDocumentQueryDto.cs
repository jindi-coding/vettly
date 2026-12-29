// <copyright file="AdminEmployerDocumentQueryDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    public class AdminEmployerDocumentQueryDto
    {
        public string? Status { get; set; }

        public int? EmployerProfileId { get; set; }

        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 20;
    }
}
