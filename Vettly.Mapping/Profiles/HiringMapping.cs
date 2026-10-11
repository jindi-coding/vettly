// <copyright file="HiringMapping.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Mapping.Profiles;

using System.Text.Json;
using Mapster;
using Vettly.Dto.Response;
using Vettly.Entities;
using Vettly.Enums;

/// <summary>
/// Mapster registration for hire requests, contracts, drafts, status history, and vehicle summaries.
/// </summary>
public class HiringMapping : IRegister
{
    /// <inheritdoc/>
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<HireContractEntity, HireContractResponseDto>();

        config.NewConfig<HireStatusHistoryEntity, HireStatusHistoryResponseDto>();

        config.NewConfig<VehicleEntity, HireRequestVehicleSummaryDto>()
            .Map(dest => dest.ManufacturerName, src => src.VehicleManufacturer != null ? src.VehicleManufacturer.Name : string.Empty)
            .Map(dest => dest.ModelName, src => src.VehicleModel != null ? src.VehicleModel.Name : string.Empty);

        config.NewConfig<HireRequestDraftEntity, HireRequestDraftResponseDto>()
            .Map(dest => dest.WorkerProfileId, src => src.WorkerProfileId.ToString())
            .Ignore(dest => dest.DraftData)
            .AfterMapping((src, dest) =>
            {
                try
                {
                    dest.DraftData = JsonSerializer.Deserialize<JsonElement>(src.DraftJson);
                }
                catch
                {
                    dest.DraftData = JsonSerializer.Deserialize<JsonElement>("{}");
                }
            });

        config.NewConfig<HireRequestEntity, HireRequestResponseDto>()
            .Map(dest => dest.EmployerCompanyName, src => src.EmployerProfile != null ? src.EmployerProfile.CompanyName : string.Empty)
            .Map(dest => dest.WorkerProfileId, src => src.WorkerProfileId.ToString())
            .Map(dest => dest.WorkerProfileNumericId, src => src.WorkerProfileId)
            .Map(dest => dest.WorkerDisplayName, src => src.WorkerProfile != null
                ? $"{src.WorkerProfile.FirstName} {src.WorkerProfile.LastName}".Trim()
                : string.Empty)
            .Map(dest => dest.OccupationName, src => src.ProfileOccupation != null
                ? src.ProfileOccupation.Occupation.Name
                : string.Empty)
            .Map(dest => dest.Status, src => src.Status == HireRequestStatus.Submitted ? "Pending"
                : src.Status == HireRequestStatus.HiringStarted ? "Started"
                : src.Status.ToString())
            .Map(dest => dest.StatusLabel, src => src.Status == HireRequestStatus.Submitted ? "Pending"
                : src.Status == HireRequestStatus.HiringStarted ? "Started"
                : src.Status.ToString())
            .Map(dest => dest.BudgetRate, src => src.BudgetRate ?? src.OfferedHourlyRate)
            .Map(dest => dest.CreatedAt, src => src.RequestedAt)
            .Ignore(dest => dest.RequirementDetails!)
            .AfterMapping((src, dest) =>
            {
                dest.RequirementDetails = string.IsNullOrWhiteSpace(src.RequirementDetails)
                    ? null
                    : JsonSerializer.Deserialize<JsonElement>(src.RequirementDetails);
                dest.History = dest.History.OrderByDescending(h => h.ChangedAt).ToList();
            });
    }
}
