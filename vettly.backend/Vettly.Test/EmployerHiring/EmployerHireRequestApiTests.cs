// <copyright file="EmployerHireRequestApiTests.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Test.EmployerHiring
{
    using Vettly.Dto.Requests;
    using Vettly.Validations.Requests;

    /// <summary>
    /// Covers the employer hire-request API surface: routes, DTO shapes, validation, and the hiring
    /// service's dashboard, inbox, start, accept, and reject workflows.
    /// </summary>
    public class EmployerHireRequestApiTests
    {
        /// <summary>Verifies that the hiring controller exposes employer and worker hire-request endpoints under the correct policies and routes.</summary>
        [Fact]
        public void HiringController_ExposesEmployerHireRequestEndpointWithEmployerPolicy()
        {
            var routeConstants = File.ReadAllText(GetRouteConstantsPath());
            var controller = File.ReadAllText(GetHiringControllerPath());

            Assert.Contains("HiringControlerBase = ApiBase + \"/hiring\"", routeConstants);
            Assert.Contains("HiringEmployerRequests = \"employer/requests\"", routeConstants);
            Assert.Contains("[Authorize(Policy = AuthPolicyConstants.EmployerAccountOnly)]", controller);
            Assert.Contains("[HttpPost(RouteConstants.HiringEmployerRequests)]", controller);
            Assert.Contains("Task<ActionResult<ResponseDto<HireRequestResponseDto>>> CreateHireRequest([FromBody] CreateHireRequestDto request, CancellationToken cancellationToken)", controller);
            Assert.Contains("[HttpGet(RouteConstants.HiringEmployerRequests)]", controller);
            Assert.Contains("GetEmployerHireRequests([FromQuery] EmployerHireRequestQueryDto request, CancellationToken cancellationToken)", controller);
            Assert.Contains("[Authorize(Policy = AuthPolicyConstants.WorkerOnly)]", controller);
            Assert.Contains("[HttpGet(RouteConstants.HiringWorkerRequests)]", controller);
            Assert.Contains("GetWorkerHireRequests([FromQuery] WorkerHireRequestQueryDto request, CancellationToken cancellationToken)", controller);
        }

        /// <summary>Verifies that the create hire request and response DTOs expose the fields the frontend and legacy payloads depend on.</summary>
        [Fact]
        public void CreateHireRequestDto_ContainsFrontendAndLegacyPayloadFields()
        {
            var dto = File.ReadAllText(GetDtoPath("CreateHireRequestDto.cs"));
            var responseDto = File.ReadAllText(GetResponseDtoPath("HireRequestResponseDto.cs"));

            Assert.Contains("public string WorkerProfileId", dto);
            Assert.Contains("public string Role", dto);
            Assert.Contains("public DateTime? StartDate", dto);
            Assert.Contains("public DateTime? EndDate", dto);
            Assert.Contains("public string Duration", dto);
            Assert.Contains("public decimal? BudgetRate", dto);
            Assert.Contains("public string WorkLocation", dto);
            Assert.Contains("public string WorkerProfileId", responseDto);
            Assert.Contains("public int WorkerProfileNumericId", responseDto);
            Assert.Contains("public string StatusLabel", responseDto);
            Assert.Contains("public DateTime CreatedAt", responseDto);
        }

        /// <summary>Verifies that the employer hiring dashboard query, item, and response DTOs expose the paginated shape the frontend expects.</summary>
        [Fact]
        public void EmployerHiringDashboardDtos_ExposePaginatedFrontendShape()
        {
            var queryDto = File.ReadAllText(GetDtoPath("EmployerHireRequestQueryDto.cs"));
            var itemDto = File.ReadAllText(GetResponseDtoPath("EmployerHireRequestDashboardItemDto.cs"));
            var responseDto = File.ReadAllText(GetResponseDtoPath("EmployerHireRequestDashboardResponseDto.cs"));

            Assert.Contains("public int Page { get; set; } = 1", queryDto);
            Assert.Contains("public int PageSize { get; set; } = 10", queryDto);
            Assert.Contains("public string Status", queryDto);
            Assert.Contains("public string WorkerProfileId", itemDto);
            Assert.Contains("public string WorkerName", itemDto);
            Assert.Contains("public string MaskedWorkerName", itemDto);
            Assert.Contains("public string PrimaryOccupation", itemDto);
            Assert.Contains("public string Location", itemDto);
            Assert.Contains("public bool CanStart", itemDto);
            Assert.Contains("IReadOnlyList<EmployerHireRequestDashboardItemDto> Data", responseDto);
            Assert.Contains("public int Total", responseDto);
        }

        /// <summary>Verifies that the worker hire-request inbox query, item, and response DTOs expose the paginated shape the frontend expects.</summary>
        [Fact]
        public void WorkerHireRequestInboxDtos_ExposePaginatedFrontendShape()
        {
            var queryDto = File.ReadAllText(GetDtoPath("WorkerHireRequestQueryDto.cs"));
            var itemDto = File.ReadAllText(GetResponseDtoPath("WorkerHireRequestInboxItemDto.cs"));
            var responseDto = File.ReadAllText(GetResponseDtoPath("WorkerHireRequestInboxResponseDto.cs"));

            Assert.Contains("public int Page { get; set; } = 1", queryDto);
            Assert.Contains("public int PageSize { get; set; } = 10", queryDto);
            Assert.Contains("public string Status", queryDto);
            Assert.Contains("public string EmployerId", itemDto);
            Assert.Contains("public string EmployerName", itemDto);
            Assert.Contains("public string CompanyName", itemDto);
            Assert.Contains("public string CompanyIndustry", itemDto);
            Assert.Contains("public string CompanyEmail", itemDto);
            Assert.Contains("public string CompanyPhone", itemDto);
            Assert.Contains("public bool CanAccept", itemDto);
            Assert.Contains("public bool CanReject", itemDto);
            Assert.Contains("IReadOnlyList<WorkerHireRequestInboxItemDto> Data", responseDto);
            Assert.Contains("public int Total", responseDto);
        }

        /// <summary>Verifies that the create hire request validator flags missing or invalid required fields on the frontend payload.</summary>
        [Fact]
        public void CreateHireRequestDtoValidator_ValidatesRequiredFrontendPayload()
        {
            var validator = new CreateHireRequestDtoValidator();
            var request = new CreateHireRequestDto
            {
                WorkerProfileId = "not-an-id",
                Role = string.Empty,
                Message = string.Empty,
                WorkLocation = string.Empty,
                BudgetRate = -1,
                StartDate = DateTime.UtcNow.Date.AddDays(5),
                EndDate = DateTime.UtcNow.Date.AddDays(4),
            };

            var result = validator.Validate(request);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, error => error.PropertyName == nameof(CreateHireRequestDto.WorkerProfileId));
            Assert.Contains(result.Errors, error => error.PropertyName == nameof(CreateHireRequestDto.Role));
            Assert.Contains(result.Errors, error => error.PropertyName == nameof(CreateHireRequestDto.Message));
            Assert.Contains(result.Errors, error => error.PropertyName == nameof(CreateHireRequestDto.WorkLocation));
            Assert.Contains(result.Errors, error => error.PropertyName == nameof(CreateHireRequestDto.BudgetRate));
            Assert.Contains(result.Errors, error => error.PropertyName == nameof(CreateHireRequestDto.EndDate));
        }

        /// <summary>Verifies that the create hire request validator requires a start date and either an end date or a duration.</summary>
        [Fact]
        public void CreateHireRequestDtoValidator_RequiresStartDateAndEndDateOrDuration()
        {
            var validator = new CreateHireRequestDtoValidator();
            var request = new CreateHireRequestDto
            {
                WorkerProfileId = "12",
                Role = "Driver",
                Message = "Please consider this opportunity.",
                WorkLocation = "Randburg, Gauteng",
                BudgetRate = 7500,
            };

            var result = validator.Validate(request);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, error => error.ErrorMessage == "A start date is required.");
            Assert.Contains(result.Errors, error => error.ErrorMessage == "Either an end date or duration is required.");
        }

        /// <summary>Verifies that the hiring service requires an active unlock (viewed-worker hire credit) before deducting a credit and creating a pending hire request.</summary>
        [Fact]
        public void HiringService_RequiresViewedWorkerHireCreditAndCreatesPendingRequest()
        {
            var service = File.ReadAllText(GetHiringServicePath());

            Assert.Contains("int.TryParse(request.WorkerProfileId, out var workerProfileId)", service);
            Assert.Contains("x.Id == workerProfileId && x.IsVisible && x.WorkerStatus == WorkerStatus.Verified && x.IsAvailable", service);
            Assert.Contains("var unlock = await this.GetActiveUnlock(currentUser.Id, workerProfileId)", service);
            Assert.Contains("if (unlock == null)", service);
            Assert.Contains("HireCreditPoolRepository.GetActiveByEmployerIdAsync", service);
            Assert.Contains("new HireCreditTransactionEntity", service);
            Assert.Contains("hireCreditPool.RemainingCredits--", service);
            Assert.Contains("x.Status == HireRequestStatus.Submitted || x.Status == HireRequestStatus.Accepted || x.Status == HireRequestStatus.HiringStarted", service);
            Assert.Contains("Status = HireRequestStatus.Submitted", service);
            Assert.Contains("Role = request.Role.Trim()", service);
            Assert.Contains("BudgetRate = budgetRate", service);
            Assert.Contains("WorkLocation = request.WorkLocation.Trim()", service);
            Assert.Contains("Duration = request.Duration.Trim()", service);
        }

        /// <summary>Verifies that the employer hiring dashboard supports pagination, status filtering, and maps internal statuses to dashboard-facing labels.</summary>
        [Fact]
        public void HiringService_DashboardSupportsPaginationFilteringAndStatusLabels()
        {
            var service = File.ReadAllText(GetHiringServicePath());
            var contract = File.ReadAllText(GetServiceContractPath());

            Assert.Contains("ResponseDto<EmployerHireRequestDashboardResponseDto>", contract);
            Assert.Contains("Math.Max(request.Page, 1)", service);
            Assert.Contains("Math.Clamp(request.PageSize, 1, 50)", service);
            Assert.Contains("ResolveDashboardStatus(request.Status)", service);
            Assert.Contains("requests.Where(x => x.Status == statusFilter.Value)", service);
            Assert.Contains("Skip((page - 1) * pageSize)", service);
            Assert.Contains("Take(pageSize)", service);
            Assert.Contains("Status = ToDashboardStatus(request.Status)", service);
            Assert.Contains("CanStart = request.Status == HireRequestStatus.Accepted", service);
            Assert.Contains("\"pending\" => HireRequestStatus.Submitted", service);
            Assert.Contains("\"started\" => HireRequestStatus.HiringStarted", service);
        }

        /// <summary>Verifies that the worker hire-request inbox supports pagination and status filtering, and is scoped to the authenticated worker's own profile.</summary>
        [Fact]
        public void HiringService_WorkerInboxSupportsPaginationFilteringAndWorkerOnlyScope()
        {
            var service = File.ReadAllText(GetHiringServicePath());
            var contract = File.ReadAllText(GetServiceContractPath());

            Assert.Contains("ResponseDto<WorkerHireRequestInboxResponseDto>", contract);
            Assert.Contains("GetWorkerHireRequests(WorkerHireRequestQueryDto request", service);
            Assert.Contains("currentUser?.Profile == null", service);
            Assert.Contains("GetHireRequestsForWorkerInbox(currentUser.Profile.Id)", service);
            Assert.Contains("x.WorkerProfileId == workerProfileId", service);
            Assert.Contains("WorkerInboxHireRequestIncludes", service);
            Assert.Contains("requests.Where(x => x.Status == statusFilter.Value)", service);
            Assert.Contains("Select(MapWorkerInboxItem)", service);
            Assert.Contains("CompanyEmail = employer.CompanyEmail", service);
            Assert.Contains("CanAccept = request.Status == HireRequestStatus.Submitted", service);
            Assert.Contains("CanReject = request.Status == HireRequestStatus.Submitted", service);
        }

        /// <summary>Verifies that starting a hire request requires employer ownership and an Accepted state, and rejects a request that has already been started.</summary>
        [Fact]
        public void HiringService_StartRequiresOwnershipAcceptedStateAndPreventsDuplicateStart()
        {
            var service = File.ReadAllText(GetHiringServicePath());

            Assert.Contains("hireRequest.EmployerProfileId != currentUser.EmployerProfile.Id", service);
            Assert.Contains("hireRequest.Status == HireRequestStatus.HiringStarted", service);
            Assert.Contains("Validation = CustomValidation.Conflict", service);
            Assert.Contains("hireRequest.Status != HireRequestStatus.Accepted", service);
            Assert.Contains("Validation = CustomValidation.BadRequest", service);
            Assert.Contains("HireRequestStatus.HiringStarted", service);
        }

        /// <summary>Verifies that a worker accepting or rejecting a hire request requires ownership and a Submitted state, and that rejection requires a reason.</summary>
        [Fact]
        public void HiringService_WorkerAcceptRejectRequiresOwnershipPendingStateAndRejectReason()
        {
            var service = File.ReadAllText(GetHiringServicePath());

            Assert.Contains("hireRequest.WorkerProfileId != currentUser.Profile.Id", service);
            Assert.Contains("hireRequest.Status != HireRequestStatus.Submitted", service);
            Assert.Contains("Validation = CustomValidation.Conflict", service);
            Assert.Contains("status == HireRequestStatus.Rejected && string.IsNullOrWhiteSpace(request.Reason)", service);
            Assert.Contains("Validation = CustomValidation.BadRequest", service);
            Assert.Contains("hireWorkflowService.TransitionAsync(hireRequest, status, currentUser.Id, \"Worker\"", service);
            Assert.Contains("request.RespondedAt = DateTime.UtcNow", File.ReadAllText(GetWorkflowServicePath()));
        }

        /// <summary>Verifies that the hire request entity and EF model store the frontend payload fields with the expected constraints and index the created date.</summary>
        [Fact]
        public void HireRequestSchema_StoresFrontendPayloadAndIndexesCreatedDate()
        {
            var entity = File.ReadAllText(GetEntityPath("HireRequestEntity.cs"));
            var model = File.ReadAllText(GetModelPath());
            var migration = File.ReadAllText(GetMigrationPath("20260527220000_EmployerHireRequestPayloadConsolidation.cs"));

            Assert.Contains("public string Role", entity);
            Assert.Contains("public decimal? BudgetRate", entity);
            Assert.Contains("public string Duration", entity);
            Assert.Contains("public string WorkLocation", entity);
            Assert.Contains("entity.Property(e => e.Role).HasMaxLength(120)", model);
            Assert.Contains("entity.Property(e => e.WorkLocation).HasMaxLength(200)", model);
            Assert.Contains("entity.HasIndex(e => e.CreatedDate)", model);
            Assert.Contains("AddColumn<string>", migration);
            Assert.Contains("IX_HireRequest_CreatedDate", migration);
        }

        private static string GetRouteConstantsPath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Utilities", "RouteConstants.cs"));
        }

        private static string GetHiringControllerPath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Web", "Controllers", "HiringController.cs"));
        }

        private static string GetHiringServicePath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Service", "HiringService.cs"));
        }

        private static string GetServiceContractPath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Interface", "Services", "IHiringService.cs"));
        }

        private static string GetWorkflowServicePath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Service", "HireWorkflowService.cs"));
        }

        private static string GetModelPath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Data", "Context", "OnModelCreation.cs"));
        }

        private static string GetMigrationPath(string fileName)
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Data", "Migrations", fileName));
        }

        private static string GetDtoPath(string fileName)
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Dto", "Requests", fileName));
        }

        private static string GetResponseDtoPath(string fileName)
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Dto", "Response", fileName));
        }

        private static string GetEntityPath(string fileName)
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Entities", fileName));
        }
    }
}
