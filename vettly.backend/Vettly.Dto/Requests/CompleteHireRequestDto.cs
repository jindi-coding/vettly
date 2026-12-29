// <copyright file="CompleteHireRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    /// <summary>
    /// Employer payload to mark a hire engagement as completed.
    /// </summary>
    public class CompleteHireRequestDto
    {
        public string? CompletionNotes { get; set; }
    }
}
