// <copyright file="RatingsMapping.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Mapping.Profiles;

using Mapster;
using Vettly.Dto.Requests;
using Vettly.Dto.Response;
using Vettly.Entities;

/// <summary>
/// Mapster registration for ratings, reviews, criteria scores, disputes, and review cycles.
/// </summary>
public class RatingsMapping : IRegister
{
    /// <inheritdoc/>
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<RatingEntity, RatingResponseDto>()
            .Map(dest => dest.RatingId, src => src.Id)
            .Map(dest => dest.Direction, src => src.Direction.ToString())
            .Map(dest => dest.Status, src => src.Status.ToString());

        config.NewConfig<RatingCriteriaScoreEntity, RatingCriteriaScoreDto>();

        config.NewConfig<ReviewEntity, ReviewResponseDto>()
            .Map(dest => dest.ReviewId, src => src.Id)
            .Map(dest => dest.ModerationStatus, src => src.ModerationStatus.ToString());

        config.NewConfig<ReviewDisputeEntity, ReviewDisputeResponseDto>()
            .Map(dest => dest.Status, src => src.Status.ToString())
            .Map(dest => dest.CreatedDate, src => src.CreatedDate);

        config.NewConfig<EngagementReviewCycleEntity, ReviewCycleResponseDto>()
            .Map(dest => dest.Status, src => src.Status.ToString());
    }
}
