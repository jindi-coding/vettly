// <copyright file="StorageSettings.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Configuration
{
    using Vettly.Enums;

    /// <summary>
    /// Configures where uploaded document bytes are stored. Bound from the <c>Values:Storage</c> section.
    /// Defaults to database Base64 storage so local/dev environments need no MinIO.
    /// </summary>
    public class StorageSettings
    {
        /// <summary>
        /// The active storage backend. <see cref="StorageProvider.Database"/> (default) stores Base64 in the
        /// database; <see cref="StorageProvider.Minio"/> stores objects in MinIO / S3.
        /// </summary>
        public StorageProvider Provider { get; set; } = StorageProvider.Database;

        /// <summary>
        /// The S3 API endpoint of the MinIO server (e.g. <c>http://minio:9000</c>). Required when
        /// <see cref="Provider"/> is <see cref="StorageProvider.Minio"/>.
        /// </summary>
        public string Endpoint { get; set; } = string.Empty;

        /// <summary>
        /// The MinIO access key (S3 access key id).
        /// </summary>
        public string AccessKey { get; set; } = string.Empty;

        /// <summary>
        /// The MinIO secret key (S3 secret access key).
        /// </summary>
        public string SecretKey { get; set; } = string.Empty;

        /// <summary>
        /// The bucket that holds private (sensitive) objects such as verification documents.
        /// Served only by streaming through the API.
        /// </summary>
        public string PrivateBucketName { get; set; } = "vettly";

        /// <summary>
        /// The bucket that holds publicly-readable objects (e.g. avatars, logos). Anonymous download.
        /// </summary>
        public string PublicBucketName { get; set; } = "vettly-public";

        /// <summary>
        /// The S3 region to advertise. MinIO ignores it but the SDK requires a value.
        /// </summary>
        public string Region { get; set; } = "us-east-1";

        /// <summary>
        /// Whether to use path-style addressing (required by MinIO).
        /// </summary>
        public bool ForcePathStyle { get; set; } = true;

        /// <summary>
        /// Optional key prefix prepended to every object key (useful for namespacing a shared bucket).
        /// </summary>
        public string? KeyPrefix { get; set; }
    }
}
