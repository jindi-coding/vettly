// <copyright file="ReputationMapping.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Mapping.Profiles;

using Mapster;
using Vettly.Dto.Response;
using Vettly.Entities;

/// <summary>
/// Mapster registration for reputation profiles and employer trust scores.
/// </summary>
public class ReputationMapping : IRegister
{
    /// <inheritdoc/>
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<ReputationProfileEntity, ReputationProfileResponseDto>()
            .Map(dest => dest.ProfileType, src => src.ProfileType.ToString());

        config.NewConfig<EmployerTrustScoreEntity, EmployerTrustScoreResponseDto>();
    }
}
