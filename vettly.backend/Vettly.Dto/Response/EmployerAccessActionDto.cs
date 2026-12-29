// <copyright file="EmployerAccessActionDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Represents a single employer marketplace action — either permitted or blocked.
    /// </summary>
    public class EmployerAccessActionDto
    {
        public string Key { get; set; } = string.Empty;

        public string Label { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string? Href { get; set; }

        public string? Reason { get; set; }
    }
}
