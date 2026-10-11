// <copyright file="BillingValidatorTests.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Test.Billing;

using Vettly.Dto.Requests.Billing;
using Vettly.Validations.Billing;

/// <summary>Covers FluentValidation rules for the billing request DTOs used to create and renew subscriptions, unlocks, and verification/premium-support purchases.</summary>
public class BillingValidatorTests
{
    /// <summary>Verifies that a valid employer subscription request passes validation.</summary>
    [Fact]
    public void CreateEmployerSubscriptionRequestValidator_AcceptsValidRequest()
    {
        var validator = new CreateEmployerSubscriptionRequestDtoValidator();
        var valid = validator.Validate(new CreateEmployerSubscriptionRequestDto
        {
            BillingPlanId = 1,
            Provider = "Paystack",
            IdempotencyKey = Guid.NewGuid().ToString(),
        });

        Assert.True(valid.IsValid);
    }

    /// <summary>Verifies that a zero billing plan identifier fails validation for a new employer subscription request.</summary>
    [Fact]
    public void CreateEmployerSubscriptionRequestValidator_RejectsZeroBillingPlanId()
    {
        var validator = new CreateEmployerSubscriptionRequestDtoValidator();
        var invalid = validator.Validate(new CreateEmployerSubscriptionRequestDto
        {
            BillingPlanId = 0,
            Provider = "Paystack",
        });

        Assert.False(invalid.IsValid);
        Assert.Contains(invalid.Errors, error => error.PropertyName == nameof(CreateEmployerSubscriptionRequestDto.BillingPlanId));
    }

    /// <summary>Verifies that an empty payment provider fails validation for a new employer subscription request.</summary>
    [Fact]
    public void CreateEmployerSubscriptionRequestValidator_RejectsEmptyProvider()
    {
        var validator = new CreateEmployerSubscriptionRequestDtoValidator();
        var invalid = validator.Validate(new CreateEmployerSubscriptionRequestDto
        {
            BillingPlanId = 1,
            Provider = string.Empty,
        });

        Assert.False(invalid.IsValid);
        Assert.Contains(invalid.Errors, error => error.PropertyName == nameof(CreateEmployerSubscriptionRequestDto.Provider));
    }

    /// <summary>Verifies that a valid subscription renewal request passes validation.</summary>
    [Fact]
    public void RenewEmployerSubscriptionRequestValidator_AcceptsValidRequest()
    {
        var validator = new RenewEmployerSubscriptionRequestDtoValidator();
        var valid = validator.Validate(new RenewEmployerSubscriptionRequestDto
        {
            SubscriptionId = 1,
            Provider = "Paystack",
            IdempotencyKey = Guid.NewGuid().ToString(),
        });

        Assert.True(valid.IsValid);
    }

    /// <summary>Verifies that a zero subscription identifier fails validation for a subscription renewal request.</summary>
    [Fact]
    public void RenewEmployerSubscriptionRequestValidator_RejectsZeroSubscriptionId()
    {
        var validator = new RenewEmployerSubscriptionRequestDtoValidator();
        var invalid = validator.Validate(new RenewEmployerSubscriptionRequestDto
        {
            SubscriptionId = 0,
            Provider = "Paystack",
        });

        Assert.False(invalid.IsValid);
        Assert.Contains(invalid.Errors, error => error.PropertyName == nameof(RenewEmployerSubscriptionRequestDto.SubscriptionId));
    }

    /// <summary>Verifies that a valid unlock credits purchase request passes validation.</summary>
    [Fact]
    public void PurchaseUnlockCreditsRequestValidator_AcceptsValidRequest()
    {
        var validator = new PurchaseUnlockCreditsRequestDtoValidator();
        var valid = validator.Validate(new PurchaseUnlockCreditsRequestDto
        {
            BillingPlanId = 1,
            Provider = "Paystack",
            IdempotencyKey = Guid.NewGuid().ToString(),
        });

        Assert.True(valid.IsValid);
    }

    /// <summary>Verifies that a zero billing plan identifier fails validation for an unlock credits purchase request.</summary>
    [Fact]
    public void PurchaseUnlockCreditsRequestValidator_RejectsZeroBillingPlanId()
    {
        var validator = new PurchaseUnlockCreditsRequestDtoValidator();
        var invalid = validator.Validate(new PurchaseUnlockCreditsRequestDto
        {
            BillingPlanId = 0,
            Provider = "Paystack",
        });

        Assert.False(invalid.IsValid);
        Assert.Contains(invalid.Errors, error => error.PropertyName == nameof(PurchaseUnlockCreditsRequestDto.BillingPlanId));
    }

    /// <summary>Verifies that a valid unlock worker profile request passes validation.</summary>
    [Fact]
    public void UnlockWorkerProfileRequestValidator_AcceptsValidRequest()
    {
        var validator = new UnlockWorkerProfileRequestDtoValidator();
        var valid = validator.Validate(new UnlockWorkerProfileRequestDto
        {
            WorkerProfileId = 1,
            ProfileOccupationId = 1,
        });

        Assert.True(valid.IsValid);
    }

    /// <summary>Verifies that a zero worker profile identifier fails validation for an unlock worker profile request.</summary>
    [Fact]
    public void UnlockWorkerProfileRequestValidator_RejectsZeroWorkerProfileId()
    {
        var validator = new UnlockWorkerProfileRequestDtoValidator();
        var invalid = validator.Validate(new UnlockWorkerProfileRequestDto
        {
            WorkerProfileId = 0,
            ProfileOccupationId = 1,
        });

        Assert.False(invalid.IsValid);
        Assert.Contains(invalid.Errors, error => error.PropertyName == nameof(UnlockWorkerProfileRequestDto.WorkerProfileId));
    }

    /// <summary>Verifies that a valid worker verification payment request passes validation.</summary>
    [Fact]
    public void CreateWorkerVerificationPaymentRequestValidator_AcceptsValidRequest()
    {
        var validator = new CreateWorkerVerificationPaymentRequestDtoValidator();
        var valid = validator.Validate(new CreateWorkerVerificationPaymentRequestDto
        {
            BillingPlanId = 1,
            Provider = "Paystack",
            IdempotencyKey = Guid.NewGuid().ToString(),
        });

        Assert.True(valid.IsValid);
    }

    /// <summary>Verifies that a valid worker access renewal request passes validation.</summary>
    [Fact]
    public void RenewWorkerAccessRequestValidator_AcceptsValidRequest()
    {
        var validator = new RenewWorkerAccessRequestDtoValidator();
        var valid = validator.Validate(new RenewWorkerAccessRequestDto
        {
            WorkerAccessId = 1,
            Provider = "Paystack",
            IdempotencyKey = Guid.NewGuid().ToString(),
        });

        Assert.True(valid.IsValid);
    }

    /// <summary>Verifies that a valid premium support purchase request passes validation.</summary>
    [Fact]
    public void PurchasePremiumSupportRequestValidator_AcceptsValidRequest()
    {
        var validator = new PurchasePremiumSupportRequestDtoValidator();
        var valid = validator.Validate(new PurchasePremiumSupportRequestDto
        {
            BillingPlanId = 1,
            Provider = "Paystack",
            IdempotencyKey = Guid.NewGuid().ToString(),
        });

        Assert.True(valid.IsValid);
    }
}
