// <copyright file="EmployerWorkerProfileSummaryDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    using Vettly.Enums;

    /// <summary>
    /// Privacy-aware worker summary returned to employers before hiring workflows exist.
    /// </summary>
    public class EmployerWorkerProfileSummaryDto
    {
        public int ProfileId { get; set; }

        public string DisplayName { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public WorkerStatus WorkerStatus { get; set; }

        public int CompletenessPercentage { get; set; }

        public bool CanViewContactDetails { get; set; }
    }
}
