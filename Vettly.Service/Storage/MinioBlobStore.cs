// <copyright file="MinioBlobStore.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service.Storage
{
    using Amazon.S3;
    using Amazon.S3.Model;
    using Microsoft.Extensions.Options;
    using Vettly.Dto.Configuration;
    using Vettly.Entities;
    using Vettly.Enums;
    using Vettly.Interface.Services;

    /// <summary>
    /// Stores file bytes as objects in MinIO (or any S3-compatible store) using the AWS S3 SDK.
    /// Used in production; the bucket is private and content is streamed back through the API.
    /// </summary>
    internal sealed class MinioBlobStore : IFileBlobStore
    {
        private readonly StorageSettings settings;
        private readonly IAmazonS3 client;

        public MinioBlobStore(IOptions<AppSettings> appSettings)
        {
            this.settings = appSettings.Value.Storage;

            var config = new AmazonS3Config
            {
                ServiceURL = this.settings.Endpoint,
                ForcePathStyle = this.settings.ForcePathStyle,
                AuthenticationRegion = this.settings.Region,
            };

            this.client = new AmazonS3Client(this.settings.AccessKey, this.settings.SecretKey, config);
        }

        /// <inheritdoc/>
        public async Task<BlobRef> PutAsync(
            byte[] content,
            string contentType,
            string fileName,
            AttachmentScope scope,
            CancellationToken cancellationToken = default)
        {
            var key = this.BuildObjectKey(scope, fileName);

            using var stream = new MemoryStream(content, writable: false);
            var request = new PutObjectRequest
            {
                BucketName = this.BucketFor(scope.IsPublic),
                Key = key,
                InputStream = stream,
                ContentType = contentType,
                AutoCloseStream = false,
            };

            await this.client.PutObjectAsync(request, cancellationToken);

            return new BlobRef(StorageProvider.Minio, null, key);
        }

        /// <inheritdoc/>
        public async Task<Stream> OpenAsync(AttachmentsEntity attachment, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(attachment.ObjectKey))
            {
                throw new InvalidOperationException($"Attachment {attachment.Id} has no object key to read.");
            }

            var request = new GetObjectRequest
            {
                BucketName = this.BucketFor(attachment.IsPublic),
                Key = attachment.ObjectKey,
            };

            var response = await this.client.GetObjectAsync(request, cancellationToken);

            // Buffer into memory so the S3 response (and its underlying socket) can be disposed
            // before the stream is handed to the framework for the HTTP response.
            var buffer = new MemoryStream();
            await response.ResponseStream.CopyToAsync(buffer, cancellationToken);
            response.Dispose();
            buffer.Position = 0;
            return buffer;
        }

        // Lowercases and replaces any run of non-alphanumeric characters with a single hyphen.
        private static string Slug(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            var chars = value.Trim().ToLowerInvariant().Select(c => char.IsLetterOrDigit(c) ? c : '-');
            var collapsed = new string(chars.ToArray());
            while (collapsed.Contains("--"))
            {
                collapsed = collapsed.Replace("--", "-");
            }

            return collapsed.Trim('-');
        }

        private string BucketFor(bool isPublic) =>
            isPublic ? this.settings.PublicBucketName : this.settings.PrivateBucketName;

        // Builds a domain-organised key: {prefix?}/{domain}/{id}/{category}/{filename}-{timestamp}{ext}
        private string BuildObjectKey(AttachmentScope scope, string fileName)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            var baseName = Slug(Path.GetFileNameWithoutExtension(fileName));
            if (baseName.Length == 0)
            {
                baseName = "file";
            }

            var timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            var segments = new[] { Slug(scope.Domain), Slug(scope.Id), Slug(scope.Category) };
            var folder = string.Join('/', segments);
            var key = $"{folder}/{baseName}-{timestamp}{extension}";

            return string.IsNullOrWhiteSpace(this.settings.KeyPrefix)
                ? key
                : $"{this.settings.KeyPrefix.TrimEnd('/')}/{key}";
        }
    }
}
