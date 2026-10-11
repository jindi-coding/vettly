// <copyright file="AdminPlatformUserListResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Response containing all platform user accounts visible to admins.
    /// </summary>
    public class AdminPlatformUserListResponseDto
    {
        public int Count { get; set; }

        public List<AdminPlatformUserDto> Users { get; set; } = [];
    }
}
