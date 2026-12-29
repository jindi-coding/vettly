// <copyright file="AdminDemandScoreOperationsTests.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Test.AdminDemandScores
{
    /// <summary>
    /// Covers the admin demand score recalculation and search API surface: routes, DTO shapes, service
    /// recalculation/audit behaviour, search grouping, and the underlying schema/indexes.
    /// </summary>
    public class AdminDemandScoreOperationsTests
    {
        /// <summary>Verifies that the demand score controller exposes the admin recalculation, history, and search routes under the admin-only policy.</summary>
        [Fact]
        public void DemandScoreController_ExposesAdminOperationsAndSearchRoutes()
        {
            var routes = File.ReadAllText(GetRouteConstantsPath());
            var controller = File.ReadAllText(GetControllerPath("DemandScoreController.cs"));

            Assert.Contains("DemandScoreProfileOccupationRecalculate = \"profile-occupations/{profileOccupationId:int}/recalculate\"", routes);
            Assert.Contains("DemandScoreProfileRecalculate = \"profiles/{profileId:int}/recalculate\"", routes);
            Assert.Contains("DemandScoreRecalculate = \"recalculate\"", routes);
            Assert.Contains("DemandScoreProfileOccupationHistory = \"profile-occupations/{profileOccupationId:int}/history\"", routes);
            Assert.Contains("DemandScoreSearch = \"search\"", routes);
            Assert.Contains("[Authorize(Policy = AuthPolicyConstants.AdminOnly)]", controller);
            Assert.Contains("[HttpPost(RouteConstants.DemandScoreProfileOccupationRecalculate)]", controller);
            Assert.Contains("[HttpPost(RouteConstants.DemandScoreProfileRecalculate)]", controller);
            Assert.Contains("[HttpPost(RouteConstants.DemandScoreRecalculate)]", controller);
            Assert.Contains("[HttpGet(RouteConstants.DemandScoreProfileOccupationHistory)]", controller);
            Assert.Contains("[HttpGet(RouteConstants.DemandScoreSearch)]", controller);
        }

        /// <summary>Verifies that the admin demand score recalculation, history, and search DTOs expose the fields the frontend expects.</summary>
        [Fact]
        public void AdminDemandScoreDtos_MatchFrontendShapes()
        {
            var result = File.ReadAllText(GetResponseDtoPath("AdminDemandScoreRecalculationResultDto.cs"));
            var history = File.ReadAllText(GetResponseDtoPath("AdminDemandScoreHistoryDto.cs"));
            var searchItem = File.ReadAllText(GetResponseDtoPath("DemandScoreSearchItemDto.cs"));
            var occupationSearchItem = File.ReadAllText(GetResponseDtoPath("DemandScoreOccupationSearchItemDto.cs"));
            var searchResponse = File.ReadAllText(GetResponseDtoPath("DemandScoreSearchResponseDto.cs"));

            Assert.Contains("public decimal Score", result);
            Assert.Contains("public decimal PreviousScore", result);
            Assert.Contains("public string Status", result);
            Assert.Contains("public DateTime RecalculatedAt", result);
            Assert.Contains("public string Message", result);
            Assert.Contains("public string Reason", history);
            Assert.Contains("public string CalculatedBy", history);
            Assert.Contains("public string WorkerName", searchItem);
            Assert.Contains("public string WorkerEmail", searchItem);
            Assert.Contains("public decimal ProfileDemandScore", searchItem);
            Assert.Contains("public DateTime? LastCalculatedAt", searchItem);
            Assert.Contains("public IReadOnlyList<DemandScoreOccupationSearchItemDto> Occupations", searchItem);
            Assert.Contains("public int ProfileOccupationId", occupationSearchItem);
            Assert.Contains("public string OccupationName", occupationSearchItem);
            Assert.Contains("public decimal CurrentScore", occupationSearchItem);
            Assert.Contains("public decimal? PreviousScore", occupationSearchItem);
            Assert.Contains("public string Status", occupationSearchItem);
            Assert.Contains("public DateTime? LastCalculatedAt", occupationSearchItem);
            Assert.Contains("public IReadOnlyList<DemandScoreSearchItemDto> Data", searchResponse);
        }

        /// <summary>Verifies that admin-triggered demand score recalculation records the previous score, reason, and calculated-by fields, and writes an admin audit log entry.</summary>
        [Fact]
        public void DemandScoreService_RecalculatesWithPreviousScoreHistoryAndAdminAudit()
        {
            var source = File.ReadAllText(GetServicePath("DemandScoreService.cs"));

            Assert.Contains("currentUser.UserType != UserType.Admin", source);
            Assert.Contains("RecalculateOneAsync(profileOccupationId, currentUser.Email ?? currentUser.Id, \"Admin recalculation\"", source);
            Assert.Contains("PreviousScore = previousScore", source);
            Assert.Contains("Reason = reason", source);
            Assert.Contains("CalculatedBy = calculatedBy", source);
            Assert.Contains("GlobalDemandScoreRecalculationQueued", source);
            Assert.Contains("unitOfWork.AdminAuditLogRepository.CreateAsync", source);
            Assert.Contains("Global demand score recalculation queued.", source);
        }

        /// <summary>Verifies that the demand score service returns not-found for invalid recalculation targets and supports paginated, multi-field search.</summary>
        [Fact]
        public void DemandScoreService_ReturnsNotFoundForInvalidTargetsAndSupportsSearch()
        {
            var source = File.ReadAllText(GetServicePath("DemandScoreService.cs"));

            Assert.Contains("return new ResponseDto<AdminDemandScoreRecalculationResultDto> { Validation = CustomValidation.NotFound }", source);
            Assert.Contains("return new ResponseDto<List<AdminDemandScoreHistoryDto>> { Validation = CustomValidation.NotFound }", source);
            Assert.Contains("SearchAsync(DemandScoreSearchRequestDto request", source);
            Assert.Contains("x.Profile.FirstName.ToLower().Contains(search)", source);
            Assert.Contains("x.Profile.User.Email!.ToLower().Contains(search)", source);
            Assert.Contains("x.Occupation.Name.ToLower().Contains(search)", source);
            Assert.Contains("int.TryParse(search, out var numericSearch)", source);
            Assert.Contains("x.ProfileId == numericSearch || x.Id == numericSearch", source);
            Assert.Contains(".GroupBy(item => item.ProfileId)", source);
            Assert.Contains("MapSearchItem(group.ToList(), latestHistoryByProfileOccupationId)", source);
            Assert.Contains("ProfileDemandScore = occupations.Count == 0 ? 0 : Math.Round(occupations.Average(item => item.CurrentScore), 2)", source);
            Assert.Contains("Occupations = occupations", source);
            Assert.Contains("Status = hasScore ? \"Current\" : \"NotCalculated\"", source);
            Assert.Contains("PreviousScore = latestHistory?.PreviousScore", source);
            Assert.Contains("CurrentScore = currentScore?.FinalScore ?? latestHistory?.FinalScore ?? 0", source);
            Assert.Contains("OrderByDescending(item => item.LastCalculatedAt.HasValue)", source);
            Assert.Contains("ThenByDescending(item => item.LastCalculatedAt)", source);
            Assert.Contains("Math.Clamp(request.PageSize, 1, 50)", source);
            Assert.Contains("Total = ordered.Count", source);
            Assert.Contains("Data = data", source);
        }

        /// <summary>Verifies that demand score search results are grouped by worker profile with their occupations nested underneath.</summary>
        [Fact]
        public void DemandScoreSearch_GroupsResultsByWorkerProfile()
        {
            var source = File.ReadAllText(GetServicePath("DemandScoreService.cs"));

            Assert.Contains("List<ProfileOccupationEntity> profileOccupations", source);
            Assert.Contains("IReadOnlyDictionary<int, DemandScoreHistoryEntity> latestHistoryByProfileOccupationId", source);
            Assert.Contains("var profile = profileOccupations[0].Profile", source);
            Assert.Contains(".ThenBy(item => item.OccupationName)", source);
            Assert.Contains("LastCalculatedAt = occupations", source);
            Assert.Contains("Total = ordered.Count", source);
        }

        /// <summary>Verifies that the demand score history entity and migration add the manual-recalculation metadata fields and their supporting indexes.</summary>
        [Fact]
        public void DemandScoreHistorySchema_AddsManualRecalculationMetadataAndIndexes()
        {
            var entity = File.ReadAllText(GetEntityPath("DemandScoreHistoryEntity.cs"));
            var model = File.ReadAllText(GetOnModelCreationPath());
            var migration = File.ReadAllText(GetMigrationPath("20260528233000_AdminDemandScoreOperations.cs"));

            Assert.Contains("public required int ProfileId", entity);
            Assert.Contains("public decimal PreviousScore", entity);
            Assert.Contains("public string Reason", entity);
            Assert.Contains("public string CalculatedBy", entity);
            Assert.Contains("entity.HasIndex(e => e.ProfileId)", model);
            Assert.Contains("entity.HasIndex(e => e.ProfileOccupationId)", model);
            Assert.Contains("entity.HasIndex(e => e.CalculatedAt)", model);
            Assert.Contains("IX_DemandScoreHistory_ProfileId", migration);
            Assert.Contains("IX_DemandScoreHistory_ProfileOccupationId", migration);
            Assert.Contains("IX_DemandScoreHistory_CalculatedAt", migration);
        }

        /// <summary>Verifies that a migration adds the lookup and sort indexes needed to support demand score search.</summary>
        [Fact]
        public void DemandScoreSearchListSchema_AddsLookupAndSortIndexes()
        {
            var model = File.ReadAllText(GetOnModelCreationPath());
            var migration = File.ReadAllText(GetMigrationPath("20260528234500_DemandScoreSearchListIndexes.cs"));

            Assert.Contains("entity.HasIndex(e => e.FirstName)", model);
            Assert.Contains("entity.HasIndex(e => e.LastName)", model);
            Assert.Contains("entity.HasIndex(e => e.ProfileId)", model);
            Assert.Contains("entity.HasIndex(e => e.OccupationId)", model);
            Assert.Contains("entity.HasIndex(e => e.LastCalculated)", model);
            Assert.Contains("IX_ProfileOccupation_ProfileId", migration);
            Assert.Contains("IX_Profile_FirstName", migration);
            Assert.Contains("IX_Profile_LastName", migration);
        }

        private static string GetRouteConstantsPath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Utilities", "RouteConstants.cs"));
        }

        private static string GetControllerPath(string fileName)
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Web", "Controllers", fileName));
        }

        private static string GetResponseDtoPath(string fileName)
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Dto", "Response", fileName));
        }

        private static string GetServicePath(string fileName)
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Service", fileName));
        }

        private static string GetEntityPath(string fileName)
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Entities", fileName));
        }

        private static string GetOnModelCreationPath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Data", "Context", "OnModelCreation.cs"));
        }

        private static string GetMigrationPath(string fileName)
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Data", "Migrations", fileName));
        }
    }
}
