// <copyright file="AzureStorageSettings.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Configuration
{
    /// <summary>
    /// Configures the Azure Blob Storage account used for direct-to-blob document uploads.
    /// Bound from the <c>Values:AzureStorage</c> section. The connection string must never be
    /// committed to source control; set it via user-secrets locally or an environment
    /// variable / Key Vault reference in deployed environments.
    /// </summary>
    public class AzureStorageSettings
    {
        /// <summary>
        /// The Azure Storage account connection string. Empty by default; must be supplied out of
        /// band (user-secrets, environment variable, or Key Vault) and never checked in.
        /// </summary>
        public string ConnectionString { get; set; } = string.Empty;

        /// <summary>
        /// The private blob container that holds worker/employer/vehicle/certification documents.
        /// </summary>
        public string ContainerName { get; set; } = "documents";

        /// <summary>
        /// How long an upload SAS URL (Create + Write on a single blob) remains valid.
        /// </summary>
        public int UploadSasDurationMinutes { get; set; } = 15;

        /// <summary>
        /// How long a download SAS URL (Read-only on a single blob) remains valid.
        /// </summary>
        public int DownloadSasDurationMinutes { get; set; } = 10;

        /// <summary>
        /// Browser origins permitted to PUT upload bytes directly to Azure Blob Storage. These are Azure
        /// Storage CORS origins, not the API CORS policy origins.
        /// </summary>
        public string[] AllowedOrigins { get; set; } = [];
    }
}
