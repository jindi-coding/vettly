// <copyright file="StartHiringRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    /// <summary>
    /// Employer request to start hiring after the worker accepts.
    /// </summary>
    public class StartHiringRequestDto
    {
        public DateTime? StartedAt { get; set; }

        public string TermsSummary { get; set; } = string.Empty;
    }
}
