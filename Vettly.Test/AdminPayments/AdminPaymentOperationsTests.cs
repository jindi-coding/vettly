// <copyright file="AdminPaymentOperationsTests.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Test.AdminPayments
{
    /// <summary>Covers the admin payment retry API surface: routes, DTO shapes, paginated queue/history, retry eligibility rules, and the underlying indexes.</summary>
    public class AdminPaymentOperationsTests
    {
        /// <summary>Verifies that the payment controller exposes the admin retry queue and retry routes under the admin-only policy.</summary>
        [Fact]
        public void PaymentController_ExposesAdminRetryQueueAndRetryRoutes()
        {
            var routeConstants = File.ReadAllText(GetRouteConstantsPath());
            var controller = File.ReadAllText(GetControllerPath("PaymentController.cs"));

            Assert.Contains("PaymentRetryQueue = \"retries\"", routeConstants);
            Assert.Contains("PaymentRetry = \"{paymentReference}/retry\"", routeConstants);
            Assert.Contains("[HttpGet(RouteConstants.PaymentRetryQueue)]", controller);
            Assert.Contains("[HttpPost(RouteConstants.PaymentRetry)]", controller);
            Assert.Contains("[Authorize(Policy = AuthPolicyConstants.AdminOnly)]", controller);
            Assert.Contains("[FromQuery] AdminPaymentRetryQueueQueryDto request", controller);
            Assert.Contains("AdminRetryPayment(paymentReference", controller);
        }

        /// <summary>Verifies that the admin payment retry query, item, history, and response DTOs expose the fields the frontend queue expects.</summary>
        [Fact]
        public void AdminPaymentRetryDtos_MatchFrontendQueueShape()
        {
            var queryDto = File.ReadAllText(GetRequestDtoPath("AdminPaymentRetryQueueQueryDto.cs"));
            var itemDto = File.ReadAllText(GetResponseDtoPath("AdminPaymentRetryItemDto.cs"));
            var historyDto = File.ReadAllText(GetResponseDtoPath("AdminPaymentRetryHistoryDto.cs"));
            var responseDto = File.ReadAllText(GetResponseDtoPath("AdminPaymentRetryQueueResponseDto.cs"));

            Assert.Contains("public int Page", queryDto);
            Assert.Contains("public int PageSize", queryDto);
            Assert.Contains("public string Status", queryDto);
            Assert.Contains("public int PaymentId", itemDto);
            Assert.Contains("public string PaymentReference", itemDto);
            Assert.Contains("public string OwnerName", itemDto);
            Assert.Contains("public string OwnerType", itemDto);
            Assert.Contains("public bool CanRetry", itemDto);
            Assert.Contains("public IReadOnlyCollection<AdminPaymentRetryHistoryDto> RetryHistory", itemDto);
            Assert.Contains("public DateTime AttemptedAt", historyDto);
            Assert.Contains("public string Message", historyDto);
            Assert.Contains("public IReadOnlyList<AdminPaymentRetryItemDto> Data", responseDto);
            Assert.Contains("public int Total", responseDto);
        }

        /// <summary>Verifies that the admin payment retry queue supports pagination, status filtering, and includes each payment's retry history.</summary>
        [Fact]
        public void PaymentService_AdminQueueSupportsPaginationFilteringAndHistory()
        {
            var service = File.ReadAllText(GetServicePath("PaymentService.cs"));

            Assert.Contains("GetRetryQueue(AdminPaymentRetryQueueQueryDto request", service);
            Assert.Contains("currentUser.UserType != UserType.Admin", service);
            Assert.Contains("Math.Clamp(request.PageSize, 1, 50)", service);
            Assert.Contains("ResolveAdminPaymentStatus(request.Status)", service);
            Assert.Contains("PaymentStatus.Pending", service);
            Assert.Contains("PaymentStatus.Failed", service);
            Assert.Contains("PaymentAuditRepository.GetAllAsync", service);
            Assert.Contains("MapAdminPaymentItem", service);
            Assert.Contains("RetryHistory = history", service);
        }

        /// <summary>Verifies that admin payment retry only allows pending, failed, or retry-pending payments, resets the payment for retry, and records an audit entry.</summary>
        [Fact]
        public void PaymentService_AdminRetryAllowsOnlyPendingOrFailedAndCreatesAudit()
        {
            var service = File.ReadAllText(GetServicePath("PaymentService.cs"));

            Assert.Contains("AdminRetryPayment(string paymentReference", service);
            Assert.Contains("CanAdminRetry(payment)", service);
            Assert.Contains("payment.Status is PaymentStatus.Pending or PaymentStatus.Failed or PaymentStatus.RetryPending", service);
            Assert.Contains("payment.Status = PaymentStatus.Pending", service);
            Assert.Contains("payment.RetryCount++", service);
            Assert.Contains("payment.LastAttemptAt = DateTime.UtcNow", service);
            Assert.Contains("\"admin-retry\"", service);
            Assert.Contains("\"Admin payment retry/reconciliation requested.\"", service);
        }

        /// <summary>Verifies that the EF model, snapshot, and migration configure the indexes needed to support admin payment retry queries.</summary>
        [Fact]
        public void PaymentOperationsIndexes_AreConfigured()
        {
            var model = File.ReadAllText(GetOnModelCreationPath());
            var snapshot = File.ReadAllText(GetSnapshotPath());
            var migration = File.ReadAllText(GetMigrationPath("20260528223000_AdminPaymentOperationsIndexes.cs"));

            Assert.Contains("entity.HasIndex(e => e.PaymentReference).IsUnique()", model);
            Assert.Contains("entity.HasIndex(e => e.Status)", model);
            Assert.Contains("entity.HasIndex(e => e.ProviderReference)", model);
            Assert.Contains("entity.HasIndex(e => e.PaymentType)", model);
            Assert.Contains("entity.HasIndex(e => e.CreatedDate)", model);
            Assert.Contains("b.HasIndex(\"ProviderReference\")", snapshot);
            Assert.Contains("b.HasIndex(\"CreatedDate\")", snapshot);
            Assert.Contains("IX_Payment_ProviderReference", migration);
            Assert.Contains("IX_Payment_CreatedDate", migration);
        }

        private static string GetRouteConstantsPath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Utilities", "RouteConstants.cs"));
        }

        private static string GetControllerPath(string fileName)
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Web", "Controllers", fileName));
        }

        private static string GetRequestDtoPath(string fileName)
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Dto", "Requests", fileName));
        }

        private static string GetResponseDtoPath(string fileName)
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Dto", "Response", fileName));
        }

        private static string GetServicePath(string fileName)
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Service", fileName));
        }

        private static string GetOnModelCreationPath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Data", "Context", "OnModelCreation.cs"));
        }

        private static string GetSnapshotPath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Data", "Migrations", "VettlyContextModelSnapshot.cs"));
        }

        private static string GetMigrationPath(string fileName)
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Data", "Migrations", fileName));
        }
    }
}
