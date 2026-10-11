// <copyright file="UploadStatus.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// Tracks the physical upload lifecycle of an attachment's bytes (as opposed to the separate
    /// admin review lifecycle modelled by <see cref="VerificationStatus"/>). Only meaningful for
    /// <see cref="StorageProvider.Azure"/> attachments, whose bytes arrive asynchronously via a
    /// client-issued SAS PUT rather than synchronously through the API.
    /// </summary>
    public enum UploadStatus
    {
        /// <summary>A SAS upload URL was issued but the client has not yet confirmed completion.</summary>
        PendingUpload = 0,

        /// <summary>The blob was confirmed to exist in storage with valid properties.</summary>
        Uploaded = 1,

        /// <summary>Completion was requested but the blob was missing or invalid.</summary>
        Failed = 2,

        /// <summary>The blob was deleted from storage.</summary>
        Deleted = 3,
    }
}
