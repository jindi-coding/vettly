// <copyright file="BudgetTypeLookupDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    public class BudgetTypeLookupDto
    {
        public required int Id { get; set; }

        public required string Name { get; set; }

        public required string Slug { get; set; }
    }
}
