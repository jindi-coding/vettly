// <copyright file="CertificationFileResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Returns the raw file content for a single worker certification, for employer-side document preview.
    /// </summary>
    public class CertificationFileResponseDto
    {
        public string FileName { get; set; } = string.Empty;

        public string ContentType { get; set; } = string.Empty;

        public string FileBase64 { get; set; } = string.Empty;
    }
}
