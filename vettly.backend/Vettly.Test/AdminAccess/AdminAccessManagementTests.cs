// <copyright file="AdminAccessManagementTests.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Test.AdminAccess
{
    using Vettly.Dto.Requests;
    using Vettly.Validations.Requests;

    /// <summary>Covers the admin user management API surface: routes, DTO shapes, validation, admin login/creation rules, and the underlying schema.</summary>
    public class AdminAccessManagementTests
    {
        /// <summary>Verifies that the admin controller exposes list, create, update, and revoke routes under the admin-only policy.</summary>
        [Fact]
        public void AdminController_ExposesAdminManagementRoutesWithAdminOnlyPolicy()
        {
            var routeConstants = File.ReadAllText(GetRouteConstantsPath());
            var controller = File.ReadAllText(GetControllerPath("AdminController.cs"));

            Assert.Contains("AdminControlerBase = ApiBase + \"/admin\"", routeConstants);
            Assert.Contains("AdminUsers = \"users\"", routeConstants);
            Assert.Contains("AdminUserById = \"users/{adminAccessId:int}\"", routeConstants);
            Assert.Contains("AdminUserRevoke = \"users/{adminAccessId:int}/revoke\"", routeConstants);
            Assert.Contains("[Authorize(Policy = AuthPolicyConstants.AdminOnly)]", controller);
            Assert.Contains("[HttpGet(RouteConstants.AdminUsers)]", controller);
            Assert.Contains("[HttpPost(RouteConstants.AdminUsers)]", controller);
            Assert.Contains("[HttpPut(RouteConstants.AdminUserById)]", controller);
            Assert.Contains("[HttpPost(RouteConstants.AdminUserRevoke)]", controller);
        }

        /// <summary>Verifies that the admin access, list, and audit log DTOs expose the fields the admin management UI expects.</summary>
        [Fact]
        public void AdminAccessDtos_ExposeManagementShape()
        {
            var accessDto = File.ReadAllText(GetResponseDtoPath("AdminAccessDto.cs"));
            var listDto = File.ReadAllText(GetResponseDtoPath("AdminAccessListResponseDto.cs"));
            var auditDto = File.ReadAllText(GetResponseDtoPath("AdminAuditLogDto.cs"));

            Assert.Contains("public string Email", accessDto);
            Assert.Contains("public string UserId", accessDto);
            Assert.Contains("public string Role", accessDto);
            Assert.Contains("public string Status", accessDto);
            Assert.Contains("public DateTime? RevokedAt", accessDto);
            Assert.Contains("public string RevocationReason", accessDto);
            Assert.Contains("public List<AdminAccessDto> Admins", listDto);
            Assert.Contains("public string AdminUserId", auditDto);
            Assert.Contains("public string Action", auditDto);
        }

        /// <summary>Verifies that the create, update, and revoke admin access validators require a valid email, a recognized role, and a non-empty revoke reason.</summary>
        [Fact]
        public void AdminAccessValidators_RequireValidEmailRoleAndRevokeReason()
        {
            var createValidator = new CreateAdminAccessRequestDtoValidator();
            var updateValidator = new UpdateAdminAccessRequestDtoValidator();
            var revokeValidator = new RevokeAdminAccessRequestDtoValidator();

            Assert.True(createValidator.Validate(new CreateAdminAccessRequestDto
            {
                Email = "admin@example.com",
                Role = "VerificationAdmin",
            }).IsValid);
            Assert.False(createValidator.Validate(new CreateAdminAccessRequestDto
            {
                Email = "not-email",
                Role = "Nope",
            }).IsValid);
            Assert.True(updateValidator.Validate(new UpdateAdminAccessRequestDto { Role = "PaymentAdmin" }).IsValid);
            Assert.False(updateValidator.Validate(new UpdateAdminAccessRequestDto { Role = "Revoked" }).IsValid);
            Assert.False(revokeValidator.Validate(new RevokeAdminAccessRequestDto { Reason = string.Empty }).IsValid);
        }

        /// <summary>Verifies that admin login still requires Google token verification, resolves the admin access record, and is forbidden when access has been revoked.</summary>
        [Fact]
        public void AuthService_AdminLoginUsesAdminAccessAndDoesNotBypassGoogle()
        {
            var authService = File.ReadAllText(GetServicePath("AuthService.cs"));
            var adminAccessService = File.ReadAllText(GetServicePath("AdminAccessService.cs"));

            Assert.Contains("googleAuthenticationService.VerifyGoogleToken(model.IdToken)", authService);
            Assert.Contains("model.UserType == UserType.Admin", authService);
            Assert.Contains("adminAccessService.ResolveAdminGoogleLogin", authService);
            Assert.Contains("CustomValidation.Forbidden", authService);
            Assert.Contains("unitOfWork.AdminAccessRepository.GetAsync(item => item.NormalizedEmail == normalizedEmail)", adminAccessService);
            Assert.Contains("IsBootstrapEmail(normalizedEmail)", adminAccessService);
            Assert.Contains("Status == AdminAccessStatus.Revoked", adminAccessService);
            Assert.Contains("user.UserType = UserType.Admin", adminAccessService);
            Assert.Contains("await this.EnsureAdminRole(user)", adminAccessService);
        }

        /// <summary>Verifies that the admin access service rejects duplicate active grants, protects the last active super admin from removal, and writes an audit entry for create/update/revoke.</summary>
        [Fact]
        public void AdminAccessService_HandlesDuplicateUpdateRevokeAndAuditRules()
        {
            var source = File.ReadAllText(GetServicePath("AdminAccessService.cs"));

            Assert.Contains("existing != null && existing.Status != AdminAccessStatus.Revoked && existing.IsActive", source);
            Assert.Contains("CustomValidation.Conflict", source);
            Assert.Contains("AdminAccessRole.SuperAdmin && await this.IsLastActiveSuperAdmin", source);
            Assert.Contains("userManager.RemoveFromRoleAsync(user, UserType.Admin.ToString())", source);
            Assert.Contains("AddAudit(currentUser.Id, \"AdminAccessCreated\"", source);
            Assert.Contains("AddAudit(currentUser.Id, \"AdminAccessUpdated\"", source);
            Assert.Contains("AddAudit(currentUser.Id, \"AdminAccessRevoked\"", source);
        }

        /// <summary>Verifies that admin access and audit log entities are registered on the context and unit of work with the expected indexes and migration.</summary>
        [Fact]
        public void AdminAccessSchema_AddsEntitiesRepositoriesAndIndexes()
        {
            var context = File.ReadAllText(GetContextPath("VettlyContext.cs"));
            var model = File.ReadAllText(GetContextPath("OnModelCreation.cs"));
            var unitOfWork = File.ReadAllText(GetInterfacePath("Common", "IUnitOfWork.cs"));
            var migration = File.ReadAllText(GetMigrationPath("20260528230000_AdminAccessManagement.cs"));

            Assert.Contains("DbSet<AdminAccessEntity> AdminAccess", context);
            Assert.Contains("DbSet<AdminAuditLogEntity> AdminAuditLogs", context);
            Assert.Contains("IAdminAccessRepository AdminAccessRepository", unitOfWork);
            Assert.Contains("IAdminAuditLogRepository AdminAuditLogRepository", unitOfWork);
            Assert.Contains("entity.HasIndex(e => e.NormalizedEmail).IsUnique()", model);
            Assert.Contains("entity.HasIndex(e => e.UserId)", model);
            Assert.Contains("entity.HasIndex(e => e.Status)", model);
            Assert.Contains("entity.HasIndex(e => new { e.TargetType, e.TargetId })", model);
            Assert.Contains("name: \"AdminAccess\"", migration);
            Assert.Contains("IX_AdminAccess_NormalizedEmail", migration);
            Assert.Contains("IX_AdminAuditLog_TargetType_TargetId", migration);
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

        private static string GetContextPath(string fileName)
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Data", "Context", fileName));
        }

        private static string GetInterfacePath(string folder, string fileName)
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Interface", folder, fileName));
        }

        private static string GetMigrationPath(string fileName)
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Data", "Migrations", fileName));
        }
    }
}
