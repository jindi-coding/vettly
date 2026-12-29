// <copyright file="IEmployerBillingService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services;

using Vettly.Dto;
using Vettly.Dto.Requests.Billing;
using Vettly.Dto.Response;
using Vettly.Dto.Response.Billing;

public interface IEmployerBillingService
{
    Task<ResponseDto<PaymentResponseDto>> CreateSubscriptionAsync(CreateEmployerSubscriptionRequestDto request, CancellationToken cancellationToken = default);

    Task<ResponseDto<PaymentResponseDto>> RenewSubscriptionAsync(RenewEmployerSubscriptionRequestDto request, CancellationToken cancellationToken = default);

    Task<ResponseDto<PaymentResponseDto>> PurchaseUnlockCreditsAsync(PurchaseUnlockCreditsRequestDto request, CancellationToken cancellationToken = default);

    Task<ResponseDto<PaymentResponseDto>> PurchaseHireCreditsAsync(PurchaseHireCreditsRequestDto request, CancellationToken cancellationToken = default);

    Task<ResponseDto<UnlockProfileResponseDto>> UnlockWorkerProfileAsync(UnlockWorkerProfileRequestDto request, CancellationToken cancellationToken = default);

    Task<ResponseDto<List<EmployerSubscriptionResponseDto>>> GetMySubscriptionsAsync(CancellationToken cancellationToken = default);

    Task<ResponseDto<List<UnlockCreditsResponseDto>>> GetMyUnlockCreditsAsync(CancellationToken cancellationToken = default);

    Task<ResponseDto<List<ProfileUnlockTransactionResponseDto>>> GetUnlockHistoryAsync(int count, CancellationToken cancellationToken = default);

    Task<ResponseDto<bool>> CanUnlockWorkerAsync(int workerProfileId, CancellationToken cancellationToken = default);

    Task<ResponseDto<CanUnlockWorkerResponseDto>> CanUnlockWorkerDetailsAsync(int workerProfileId, CancellationToken cancellationToken = default);

    Task<ResponseDto<PaymentResponseDto>> GetPendingSubscriptionPaymentAsync(CancellationToken cancellationToken = default);
}
