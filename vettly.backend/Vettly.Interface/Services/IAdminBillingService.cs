// <copyright file="IAdminBillingService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services;

using Vettly.Dto;
using Vettly.Dto.Requests.Billing;
using Vettly.Dto.Response.Billing;

public interface IAdminBillingService
{
    Task<ResponseDto<AdminBillingDashboardResponseDto>> GetDashboardAsync(CancellationToken cancellationToken = default);

    Task<ResponseDto<List<BillingPlanResponseDto>>> GetAllPlansAsync(CancellationToken cancellationToken = default);

    Task<ResponseDto<BillingPlanResponseDto>> CreatePlanAsync(AdminCreateBillingPlanRequestDto request, CancellationToken cancellationToken = default);

    Task<ResponseDto<BillingPlanResponseDto>> UpdatePlanAsync(int planId, AdminUpdateBillingPlanRequestDto request, CancellationToken cancellationToken = default);

    Task<ResponseDto<BillingPlanResponseDto>> SetPlanActiveStateAsync(int planId, bool isActive, CancellationToken cancellationToken = default);

    Task<ResponseDto<List<EmployerSubscriptionResponseDto>>> GetAllEmployerSubscriptionsAsync(CancellationToken cancellationToken = default);

    Task<ResponseDto<List<WorkerAccessResponseDto>>> GetAllWorkerAccessAsync(CancellationToken cancellationToken = default);
}
