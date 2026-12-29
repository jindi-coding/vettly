// <copyright file="AmlScreeningRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    using Vettly.Enums;

    public sealed class AmlScreeningRequestDto
    {
        public VerificationSubjectType SubjectType { get; set; }

        public int SubjectId { get; set; }

        public string Name { get; set; } = string.Empty;

        public int Entity { get; set; }

        public string Country { get; set; } = "za";

        public string Dataset { get; set; } = "all";
    }
}
