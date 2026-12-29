// <copyright file="DocumentDownloadDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Carries a document's raw content and metadata from the service layer to the controller,
    /// which streams it back to the client as a file response.
    /// </summary>
    public class DocumentDownloadDto
    {
        /// <summary>
        /// A readable stream over the document bytes. The caller is responsible for disposing it.
        /// </summary>
        public required Stream Content { get; set; }

        /// <summary>
        /// The MIME content type of the document.
        /// </summary>
        public required string ContentType { get; set; }

        /// <summary>
        /// The original file name to suggest to the client.
        /// </summary>
        public required string FileName { get; set; }
    }
}
