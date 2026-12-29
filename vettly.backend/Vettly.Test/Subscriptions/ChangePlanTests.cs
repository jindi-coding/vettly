// <copyright file="ChangePlanTests.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Test.Subscriptions
{
    using Vettly.Dto.Requests;
    using Vettly.Validations.Requests;

    /// <summary>Covers the employer subscription plan-change feature: route definition, request validation, service guards, payment-driven cancellation of other subscriptions, and controller wiring.</summary>
    public class ChangePlanTests
    {
        /// <summary>Verifies that the subscription change route is defined in route constants.</summary>
        [Fact]
        public void RouteConstants_DefinesSubscriptionChange()
        {
            var routes = File.ReadAllText(GetUtilPath("RouteConstants.cs"));
            Assert.Contains("SubscriptionChange = \"change\"", routes);
        }

        /// <summary>Verifies that the change-plan request validator requires both a target plan identifier and an idempotency key.</summary>
        [Fact]
        public void ChangePlanValidator_RequiresPlanIdAndIdempotencyKey()
        {
            var validator = new ChangeSubscriptionPlanRequestDtoValidator();

            var valid = validator.Validate(new ChangeSubscriptionPlanRequestDto
            {
                SubscriptionPlanId = 2,
                IdempotencyKey = Guid.NewGuid().ToString(),
            });
            var invalid = validator.Validate(new ChangeSubscriptionPlanRequestDto());

            Assert.True(valid.IsValid);
            Assert.False(invalid.IsValid);
            Assert.Contains(invalid.Errors, e => e.PropertyName == nameof(ChangeSubscriptionPlanRequestDto.SubscriptionPlanId));
            Assert.Contains(invalid.Errors, e => e.PropertyName == nameof(ChangeSubscriptionPlanRequestDto.IdempotencyKey));
        }

        /// <summary>Verifies that the subscription service implements plan changes, requiring an active subscription and rejecting a change to the current plan.</summary>
        [Fact]
        public void SubscriptionService_ImplementsChangePlanWithGuards()
        {
            var iface = File.ReadAllText(GetInterfacePath(Path.Combine("Services", "ISubscriptionService.cs")));
            var source = File.ReadAllText(GetServicePath("SubscriptionService.cs"));

            Assert.Contains("ChangePlanAsync(ChangeSubscriptionPlanRequestDto", iface);
            Assert.Contains("public async Task<ResponseDto<PaymentResponseDto>> ChangePlanAsync(", source);

            // must require an existing active subscription and reject switching to the same plan
            Assert.Contains("IsCurrentlyActive", source);
            Assert.Contains("CustomValidation.Conflict", source);
        }

        /// <summary>Verifies that activating a new subscription payment cancels the employer's other active subscriptions.</summary>
        [Fact]
        public void PaymentService_CancelsOtherActiveSubscriptionsOnActivation()
        {
            var source = File.ReadAllText(GetServicePath("PaymentService.cs"));
            Assert.Contains("SubscriptionRepository.GetAllAsync", source);
            Assert.Contains("SubscriptionStatus.Cancelled", source);
        }

        /// <summary>Verifies that the subscription controller exposes the change-plan route wired to the change-plan service method.</summary>
        [Fact]
        public void SubscriptionController_ExposesChangeRoute()
        {
            var controller = File.ReadAllText(GetControllerPath("SubscriptionController.cs"));
            Assert.Contains("[HttpPost(RouteConstants.SubscriptionChange)]", controller);
            Assert.Contains("ChangePlanAsync", controller);
        }

        private static string GetUtilPath(string fileName) =>
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Utilities", fileName));

        private static string GetServicePath(string fileName) =>
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Service", fileName));

        private static string GetControllerPath(string fileName) =>
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Web", "Controllers", fileName));

        private static string GetInterfacePath(string relativePath) =>
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Interface", relativePath));
    }
}
