// <copyright file="IWorkerBillingService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services;

using Vettly.Dto;
using Vettly.Dto.Requests.Billing;
using Vettly.Dto.Response;
using Vettly.Dto.Response.Billing;

public interface IWorkerBillingService
{
    /// <summary>
    /// Returns the itemised verification pricing for the worker's occupation so they can review
    /// the cost breakdown before initiating payment.
    /// </summary>
    /// <param name="profileOccupationId">Target a specific occupation; uses the highest-demand-score occupation when null.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The pricing breakdown, or null in the data field when no occupation pricing is configured.</returns>
    Task<ResponseDto<VerificationPricingBreakdownResponseDto?>> GetVerificationPricingAsync(int? profileOccupationId, CancellationToken cancellationToken = default);

    Task<ResponseDto<PaymentResponseDto>> PurchaseVerificationAccessAsync(CreateWorkerVerificationPaymentRequestDto request, CancellationToken cancellationToken = default);

    Task<ResponseDto<PaymentResponseDto>> RenewAccessAsync(RenewWorkerAccessRequestDto request, CancellationToken cancellationToken = default);

    Task<ResponseDto<WorkerAccessResponseDto?>> GetMyActiveAccessAsync(CancellationToken cancellationToken = default);

    Task<ResponseDto<List<WorkerAccessResponseDto>>> GetMyAccessHistoryAsync(CancellationToken cancellationToken = default);

    Task<ResponseDto<bool>> HasActiveAccessAsync(CancellationToken cancellationToken = default);
}
