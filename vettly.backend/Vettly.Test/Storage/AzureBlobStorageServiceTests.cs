// <copyright file="AzureBlobStorageServiceTests.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Test.Storage
{
    using Microsoft.Extensions.Options;
    using Vettly.Dto.Configuration;
    using Vettly.Service.Storage;

    /// <summary>Tests SAS generation behavior that does not require a live Azure Storage account.</summary>
    public class AzureBlobStorageServiceTests
    {
        /// <summary>Verifies that a download SAS is scoped to the requested blob and grants read access only.</summary>
        [Fact]
        public async Task GenerateDownloadSasAsync_ValidBlob_ReturnsReadOnlyBlobScopedUri()
        {
            var service = CreateService();

            var result = await service.GenerateDownloadSasAsync("workers/42/Identity/1-document.jpg");
            var query = ParseQuery(result.DownloadUri);

            Assert.Equal("b", query["sr"]);
            Assert.Equal("r", query["sp"]);
            Assert.DoesNotContain("workers/42/Identity/2", result.DownloadUri.AbsolutePath);
            Assert.True(result.ExpiresAt > DateTimeOffset.UtcNow);
        }

        /// <summary>Verifies that an upload request rejects an empty declared content type before contacting storage.</summary>
        [Fact]
        public async Task GenerateUploadSasAsync_EmptyContentType_ThrowsArgumentException()
        {
            var service = CreateService();

            await Assert.ThrowsAsync<ArgumentException>(() =>
                service.GenerateUploadSasAsync("workers/42/Identity/1-document.jpg", string.Empty));
        }

        private static AzureBlobStorageService CreateService()
        {
            const string connectionString = "DefaultEndpointsProtocol=https;AccountName=testaccount;AccountKey=AQIDBAUGBwgJCgsMDQ4PEBESExQVFhcYGRobHB0eHyA=;EndpointSuffix=core.windows.net";
            var settings = Options.Create(new AppSettings
            {
                AzureStorage = new AzureStorageSettings
                {
                    ConnectionString = connectionString,
                    ContainerName = "documents",
                },
            });

            return new AzureBlobStorageService(settings);
        }

        private static Dictionary<string, string> ParseQuery(Uri uri) => uri.Query
            .TrimStart('?')
            .Split('&', StringSplitOptions.RemoveEmptyEntries)
            .Select(pair => pair.Split('=', 2))
            .ToDictionary(
                pair => Uri.UnescapeDataString(pair[0]),
                pair => pair.Length == 2 ? Uri.UnescapeDataString(pair[1]) : string.Empty,
                StringComparer.OrdinalIgnoreCase);
    }
}
