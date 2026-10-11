// <copyright file="UploadSelfieResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    public sealed class UploadSelfieResponseDto
    {
        public string SelfieReference { get; set; } = string.Empty;

        public string SelfieImageDataUrl { get; set; } = string.Empty;
    }
}
