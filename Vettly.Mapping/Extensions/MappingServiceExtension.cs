// <copyright file="MappingServiceExtension.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Mapping.Extensions
{
    using Mapster;
    using MapsterMapper;
    using Microsoft.Extensions.DependencyInjection;
    using Vettly.Dto.Response;
    using Vettly.Dto.Response.Billing;
    using Vettly.Entities;

    public static class MappingServiceExtension
    {
        public static IServiceCollection AddCustomMappings(this IServiceCollection services)
        {
            var config = TypeAdapterConfig.GlobalSettings;

            config.NewConfig<BillingPlanEntity, BillingPlanResponseDto>();

            config.NewConfig<EmployerSubscriptionEntity, EmployerSubscriptionResponseDto>()
                .Map(dest => dest.BillingPlan, src => src.BillingPlan)
                .Map(dest => dest.DaysUntilExpiry, src => (int)(src.ExpiryDate - DateTime.UtcNow).TotalDays);

            config.NewConfig<WorkerAccessEntity, WorkerAccessResponseDto>()
                .Map(dest => dest.BillingPlan, src => src.BillingPlan)
                .Map(dest => dest.DaysUntilExpiry, src => (int)(src.AccessExpiryDate - DateTime.UtcNow).TotalDays);

            config.NewConfig<ProfileUnlockCreditEntity, UnlockCreditsResponseDto>()
                .Map(dest => dest.BillingPlan, src => src.BillingPlan);

            config.NewConfig<ProfileUnlockTransactionEntity, ProfileUnlockTransactionResponseDto>();

            config.NewConfig<BillingEntitlementEntity, EntitlementResponseDto>();

            // Phase 13 — Occupation Requirements & Certification Types
            config.NewConfig<OccupationVerificationRequirementEntity, OccupationRequirementResponseDto>()
                .Map(dest => dest.RequirementType, src => src.RequirementType.ToString())
                .Map(dest => dest.RequirementLevel, src => src.RequirementLevel.ToString());

            config.NewConfig<CertificationTypeEntity, CertificationTypeResponseDto>();

            config.Scan(typeof(MappingServiceExtension).Assembly);

            services.AddSingleton(config);
            services.AddScoped<IMapper, ServiceMapper>();
            return services;
        }
    }
}
