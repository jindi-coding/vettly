// <copyright file="StorageProvider.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// Identifies where an attachment's bytes are physically stored.
    /// </summary>
    public enum StorageProvider
    {
        /// <summary>
        /// File bytes are stored as a Base64 string in the database (local/dev default).
        /// </summary>
        Database = 0,

        /// <summary>
        /// File bytes are stored as an object in MinIO / S3-compatible storage (production).
        /// </summary>
        Minio = 1,

        /// <summary>
        /// File bytes are stored as a blob in Azure Blob Storage, uploaded directly by the client
        /// via a short-lived SAS URL. Used for worker/employer/vehicle/certification documents.
        /// </summary>
        Azure = 2,
    }
}
