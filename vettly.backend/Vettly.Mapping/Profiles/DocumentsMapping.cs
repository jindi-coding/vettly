// <copyright file="DocumentsMapping.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Mapping.Profiles;

using Mapster;
using Vettly.Dto.Response;
using Vettly.Entities;
using Vettly.Utilities;

/// <summary>
/// Mapster registration for vehicle documents, employer documents, and vehicle responses.
/// </summary>
public class DocumentsMapping : IRegister
{
    /// <inheritdoc/>
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<VehicleDocumentEntity, VehicleDocumentResponseDto>()
            .Map(dest => dest.DocumentType, src => (int)src.DocumentType)
            .Map(dest => dest.DocumentTypeName, src => src.DocumentType.ToString())
            .Map(dest => dest.Status, src => src.Status.ToString())
            .Map(dest => dest.FileName, src => src.Attachment != null ? src.Attachment.FileName : string.Empty)
            .Map(dest => dest.ContentType, src => src.Attachment != null ? src.Attachment.Type : string.Empty)
            .Map(dest => dest.Size, src => src.Attachment != null ? (long)src.Attachment.Size : 0L)
            .Map(dest => dest.IsExpired, src => src.ExpiresAt.HasValue && src.ExpiresAt.Value <= DateTime.UtcNow)
            .Map(dest => dest.UploadStatus, src => src.Attachment != null ? src.Attachment.UploadStatus.ToString() : string.Empty);

        config.NewConfig<EmployerDocumentEntity, EmployerDocumentResponseDto>()
            .Map(dest => dest.DocumentType, src => (int)src.DocumentType)
            .Map(dest => dest.DocumentTypeName, src => src.DocumentType.ToString())
            .Map(dest => dest.Status, src => src.Status.ToString())
            .Map(dest => dest.FileName, src => src.Attachment != null ? src.Attachment.FileName : string.Empty)
            .Map(dest => dest.ContentType, src => src.Attachment != null ? src.Attachment.Type : string.Empty)
            .Map(dest => dest.Size, src => src.Attachment != null ? (long)src.Attachment.Size : 0L)
            .Map(dest => dest.IsExpired, src => src.ExpiresAt.HasValue && src.ExpiresAt.Value <= DateTime.UtcNow)
            .Map(dest => dest.UploadStatus, src => src.Attachment != null ? src.Attachment.UploadStatus.ToString() : string.Empty);

        config.NewConfig<VehicleEntity, VehicleResponseDto>()
            .Map(dest => dest.ManufacturerId, src => src.VehicleManufacturerId)
            .Map(dest => dest.ManufacturerName, src => src.VehicleManufacturer != null ? src.VehicleManufacturer.Name : string.Empty)
            .Map(dest => dest.ModelId, src => src.VehicleModelId)
            .Map(dest => dest.ModelName, src => src.VehicleModel != null ? src.VehicleModel.Name : string.Empty)
            .Map(dest => dest.Status, src => src.IsActive ? "Active" : "Inactive")
            .Map(dest => dest.CreatedAt, src => src.CreatedDate)
            .AfterMapping((src, dest) =>
            {
                var score = VehicleReadinessScoreCalculator.Calculate(src.Documents);
                dest.ReadinessScore = score;
                dest.ReadinessBadge = VehicleReadinessScoreCalculator.GetBadgeLabel(score);
            });
    }
}
