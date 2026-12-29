// <copyright file="WorkerRequiredInformationResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Response containing the worker's saved identity verification numbers.
    /// </summary>
    public class WorkerRequiredInformationResponseDto
    {
        /// <summary>Gets or sets a value indicating whether the worker has a South African identity number.</summary>
        public bool HasSouthAfricanId { get; set; }

        /// <summary>Gets or sets the worker's South African identity number, if provided.</summary>
        public string IdentityNumber { get; set; } = string.Empty;

        /// <summary>Gets or sets the worker's passport number, if provided.</summary>
        public string PassportNumber { get; set; } = string.Empty;
    }
}
