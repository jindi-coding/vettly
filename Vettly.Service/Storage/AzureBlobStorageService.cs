// <copyright file="AzureBlobStorageService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service.Storage
{
    using Azure;
    using Azure.Storage.Blobs;
    using Azure.Storage.Blobs.Models;
    using Azure.Storage.Sas;
    using Microsoft.Extensions.Options;
    using Vettly.Dto.Configuration;
    using Vettly.Interface.Services;

    /// <summary>
    /// Issues short-lived, single-blob-scoped SAS URLs against the Azure <c>documents</c> container so
    /// clients can upload/download document bytes directly to/from Azure Blob Storage. The API itself
    /// never receives or streams the file content for a normal upload — only this thin control-plane
    /// operation. The connection string used here must never be logged, and neither must any SAS URL
    /// this class returns; both are credentials.
    /// </summary>
    internal sealed class AzureBlobStorageService : IBlobStorageService
    {
        private readonly BlobServiceClient serviceClient;
        private readonly BlobContainerClient containerClient;
        private readonly AzureStorageSettings settings;
        private readonly SemaphoreSlim initializationLock = new(1, 1);
        private bool browserUploadCorsConfigured;

        public AzureBlobStorageService(IOptions<AppSettings> appSettings)
        {
            this.settings = appSettings.Value.AzureStorage;
            this.serviceClient = new BlobServiceClient(this.settings.ConnectionString);
            this.containerClient = this.serviceClient.GetBlobContainerClient(this.settings.ContainerName);
        }

        /// <inheritdoc/>
        public async Task<SasUploadResult> GenerateUploadSasAsync(
            string blobName,
            string contentType,
            CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(blobName);
            ArgumentException.ThrowIfNullOrWhiteSpace(contentType);

            // A SAS authorizes a PUT but does not create the containing container. Ensure the
            // private documents container exists before sending the client its upload URL.
            await this.containerClient.CreateIfNotExistsAsync(
                PublicAccessType.None,
                cancellationToken: cancellationToken);
            await this.EnsureBrowserUploadCorsAsync(cancellationToken);

            var blobClient = this.containerClient.GetBlobClient(blobName);
            var expiresOn = DateTimeOffset.UtcNow.AddMinutes(this.EffectiveUploadMinutes());

            var sasBuilder = new BlobSasBuilder
            {
                BlobContainerName = this.containerClient.Name,
                BlobName = blobName,
                Resource = "b",
                ExpiresOn = expiresOn,
            };

            // The browser sends the blob content type with its PUT request. BlobSasBuilder.ContentType
            // would instead add the download-only rsct response-header override to the SAS URL.
            sasBuilder.SetPermissions(BlobSasPermissions.Create | BlobSasPermissions.Write);

            if (!blobClient.CanGenerateSasUri)
            {
                throw new InvalidOperationException(
                    "Cannot generate a SAS URI: the Azure Storage connection string must include an account key.");
            }

            var uploadUri = blobClient.GenerateSasUri(sasBuilder);
            return new SasUploadResult(uploadUri, expiresOn);
        }

        /// <inheritdoc/>
        public Task<SasDownloadResult> GenerateDownloadSasAsync(
            string blobName,
            CancellationToken cancellationToken = default)
        {
            var blobClient = this.containerClient.GetBlobClient(blobName);
            var expiresOn = DateTimeOffset.UtcNow.AddMinutes(this.EffectiveDownloadMinutes());

            var sasBuilder = new BlobSasBuilder
            {
                BlobContainerName = this.containerClient.Name,
                BlobName = blobName,
                Resource = "b",
                ExpiresOn = expiresOn,
            };
            sasBuilder.SetPermissions(BlobSasPermissions.Read);

            if (!blobClient.CanGenerateSasUri)
            {
                throw new InvalidOperationException(
                    "Cannot generate a SAS URI: the Azure Storage connection string must include an account key.");
            }

            var downloadUri = blobClient.GenerateSasUri(sasBuilder);
            return Task.FromResult(new SasDownloadResult(downloadUri, expiresOn));
        }

        /// <inheritdoc/>
        public async Task DeleteAsync(string blobName, CancellationToken cancellationToken = default)
        {
            await this.containerClient.GetBlobClient(blobName).DeleteIfExistsAsync(cancellationToken: cancellationToken);
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsAsync(string blobName, CancellationToken cancellationToken = default)
        {
            var response = await this.containerClient.GetBlobClient(blobName).ExistsAsync(cancellationToken);
            return response.Value;
        }

        /// <inheritdoc/>
        public async Task<BlobPropertiesResult?> GetPropertiesAsync(string blobName, CancellationToken cancellationToken = default)
        {
            var blobClient = this.containerClient.GetBlobClient(blobName);
            try
            {
                var properties = await blobClient.GetPropertiesAsync(cancellationToken: cancellationToken);
                return new BlobPropertiesResult(
                    properties.Value.ContentLength,
                    properties.Value.ContentType,
                    properties.Value.LastModified);
            }
            catch (RequestFailedException ex) when (ex.Status == 404)
            {
                return null;
            }
        }

        private int EffectiveUploadMinutes() =>
            this.settings.UploadSasDurationMinutes > 0 ? this.settings.UploadSasDurationMinutes : 15;

        private int EffectiveDownloadMinutes() =>
            this.settings.DownloadSasDurationMinutes > 0 ? this.settings.DownloadSasDurationMinutes : 10;

        private async Task EnsureBrowserUploadCorsAsync(CancellationToken cancellationToken)
        {
            var allowedOrigins = this.settings.AllowedOrigins
                .Where(origin => !string.IsNullOrWhiteSpace(origin))
                .Select(origin => origin.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();

            if (allowedOrigins.Length == 0 || this.browserUploadCorsConfigured)
            {
                return;
            }

            await this.initializationLock.WaitAsync(cancellationToken);
            try
            {
                if (this.browserUploadCorsConfigured)
                {
                    return;
                }

                var properties = await this.serviceClient.GetPropertiesAsync(cancellationToken: cancellationToken);
                var originList = string.Join(',', allowedOrigins);
                var existingRule = properties.Value.Cors.FirstOrDefault(rule =>
                    string.Equals(rule.AllowedOrigins, originList, StringComparison.OrdinalIgnoreCase) &&
                    rule.AllowedMethods.Contains("PUT", StringComparison.OrdinalIgnoreCase));

                if (existingRule is null)
                {
                    properties.Value.Cors.Add(new BlobCorsRule
                    {
                        AllowedOrigins = originList,
                        AllowedMethods = "GET,HEAD,OPTIONS,PUT",
                        AllowedHeaders = "*",
                        ExposedHeaders = "ETag,x-ms-request-id,x-ms-version",
                        MaxAgeInSeconds = 3600,
                    });
                    await this.serviceClient.SetPropertiesAsync(properties.Value, cancellationToken);
                }

                this.browserUploadCorsConfigured = true;
            }
            finally
            {
                this.initializationLock.Release();
            }
        }
    }
}
