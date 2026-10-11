// <copyright file="EmailLogResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Single transactional email send log entry.
    /// </summary>
    public class EmailLogResponseDto
    {
        public int Id { get; set; }

        public string RecipientEmail { get; set; } = string.Empty;

        public string EmailType { get; set; } = string.Empty;

        public string Subject { get; set; } = string.Empty;

        public bool Success { get; set; }

        public string ErrorMessage { get; set; } = string.Empty;

        public DateTime SentAt { get; set; }
    }
}
