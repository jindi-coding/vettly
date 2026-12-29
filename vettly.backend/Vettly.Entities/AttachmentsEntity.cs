// <copyright file="AttachmentsEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Common;
    using Vettly.Enums;

    /// <summary>
    /// Represents an attachment entity containing file data and metadata for storage and retrieval.
    /// </summary>
    /// <remarks>The file content lives in one of three places depending on <see cref="StorageProvider"/>:
    /// a Base64-encoded string in the database (<see cref="Enums.StorageProvider.Database"/>), an object in
    /// MinIO / S3-compatible storage referenced by <see cref="ObjectKey"/> (<see cref="Enums.StorageProvider.Minio"/>),
    /// or a blob in Azure Blob Storage referenced by <see cref="BlobName"/>, uploaded directly by the client via a
    /// SAS URL (<see cref="Enums.StorageProvider.Azure"/>). Metadata (file name, size, MIME type) is always stored here.</remarks>
    [Table("Attachments")]
    public class AttachmentsEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the Base64-encoded representation of the data.
        /// Populated only when <see cref="StorageProvider"/> is <see cref="Enums.StorageProvider.Database"/>.
        /// </summary>
        public string? Base64 { get; set; }

        /// <summary>
        /// Gets or sets the object key (path) of the file in MinIO / S3-compatible storage.
        /// Populated only when <see cref="StorageProvider"/> is <see cref="Enums.StorageProvider.Minio"/>.
        /// </summary>
        public string? ObjectKey { get; set; }

        /// <summary>
        /// Gets or sets where this attachment's bytes are physically stored.
        /// </summary>
        public StorageProvider StorageProvider { get; set; } = StorageProvider.Database;

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets whether the object lives in the public bucket (anonymous-readable) rather than
        /// the private bucket. Only meaningful when <see cref="StorageProvider"/> is
        /// <see cref="Enums.StorageProvider.Minio"/>. Defaults to private.
        /// </summary>
        public bool IsPublic { get; set; }

        /// <summary>
        /// Gets or sets the name of the file associated with this instance.
        /// </summary>
        public required string FileName { get; set; }

        /// <summary>
        /// Gets or sets the size value in bytes.
        /// </summary>
        public required int Size { get; set; }

        /// <summary>
        /// Gets or sets the type identifier for the an attachment.
        /// </summary>
        public required string Type { get; set; }

        /// <summary>
        /// Gets or sets the blob name (object key) within the Azure <c>documents</c> container.
        /// Populated only when <see cref="StorageProvider"/> is <see cref="Enums.StorageProvider.Azure"/>.
        /// </summary>
        public string? BlobName { get; set; }

        /// <summary>
        /// Gets or sets the physical upload lifecycle state. For <see cref="Enums.StorageProvider.Azure"/>
        /// attachments this starts at <see cref="Enums.UploadStatus.PendingUpload"/> when the SAS URL is
        /// issued and moves to <see cref="Enums.UploadStatus.Uploaded"/> once completion is confirmed.
        /// Attachments created synchronously (Database/MinIO) are <see cref="Enums.UploadStatus.Uploaded"/>
        /// immediately.
        /// </summary>
        public UploadStatus UploadStatus { get; set; } = UploadStatus.Uploaded;

        /// <summary>
        /// Gets or sets the UTC timestamp when the upload was confirmed complete; null while pending.
        /// </summary>
        public DateTime? UploadedAt { get; set; }
    }
}
