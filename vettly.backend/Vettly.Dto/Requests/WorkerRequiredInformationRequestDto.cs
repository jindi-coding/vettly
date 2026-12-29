// <copyright file="WorkerRequiredInformationRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    /// <summary>
    /// Request used to save required worker identity information before document verification exists.
    /// </summary>
    public class WorkerRequiredInformationRequestDto
    {
        public bool HasSouthAfricanId { get; set; }

        public string IdentityNumber { get; set; } = string.Empty;

        public string PassportNumber { get; set; } = string.Empty;
    }
}
