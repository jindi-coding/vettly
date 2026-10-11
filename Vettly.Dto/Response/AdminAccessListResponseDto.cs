// <copyright file="AdminAccessListResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Response containing the full list of admin user access records.
    /// </summary>
    public class AdminAccessListResponseDto
    {
        /// <summary>Gets or sets the list of admin access entries.</summary>
        public List<AdminAccessDto> Admins { get; set; } = [];
    }
}
