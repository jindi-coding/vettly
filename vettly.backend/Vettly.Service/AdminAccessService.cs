// <copyright file="AdminAccessService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using Microsoft.AspNetCore.Identity;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Options;
    using Vettly.Dto;
    using Vettly.Dto.Configuration;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;
    using Vettly.Entities;
    using Vettly.Entities.Account;
    using Vettly.Enums;
    using Vettly.Interface.Common;
    using Vettly.Interface.Services;
    using Vettly.Utilities;

    /// <summary>
    /// Manages admin access records, role assignment, and Google login resolution for admin users.
    /// </summary>
    internal class AdminAccessService(
        IUnitOfWork unitOfWork,
        UserManager<ApplicationUserEntity> userManager,
        RoleManager<IdentityRole> roleManager,
        IOptions<AppSettings> options) : IAdminAccessService
    {
        /// <summary>
        /// Resolves or creates an admin user for a Google sign-in, bootstrapping the first super-admin if needed.
        /// </summary>
        /// <param name="email">The Google-verified email address.</param>
        /// <param name="googleSubject">The stable Google subject identifier.</param>
        /// <param name="emailVerified">Whether Google confirmed the email is verified.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The resolved admin <see cref="ApplicationUserEntity"/>, or <c>null</c> if access is denied.</returns>
        public async Task<ApplicationUserEntity?> ResolveAdminGoogleLogin(string email, string googleSubject, bool emailVerified, CancellationToken cancellationToken = default)
        {
            var normalizedEmail = NormalizeEmail(email);
            var access = await unitOfWork.AdminAccessRepository.GetAsync(item => item.NormalizedEmail == normalizedEmail);

            if (access == null && this.IsBootstrapEmail(normalizedEmail))
            {
                access = new AdminAccessEntity
                {
                    Email = email,
                    NormalizedEmail = normalizedEmail,
                    Role = AdminAccessRole.SuperAdmin,
                    Status = AdminAccessStatus.Active,
                    InvitedAt = DateTime.UtcNow,
                    ActivatedAt = DateTime.UtcNow,
                    CreatedUser = "bootstrap-admin",
                    CreatedDate = DateTime.UtcNow,
                    IsActive = true,
                };

                await unitOfWork.AdminAccessRepository.CreateAsync(access, 0, cancellationToken);
                await unitOfWork.Commit(cancellationToken);
            }

            if (access == null || access.Status == AdminAccessStatus.Revoked || !access.IsActive)
            {
                return null;
            }

            var user = await unitOfWork.ApplicationUserRepository.GetByGoogleId(googleSubject)
                ?? await userManager.FindByEmailAsync(email);

            if (user == null)
            {
                user = new ApplicationUserEntity
                {
                    Email = email,
                    EmailConfirmed = emailVerified,
                    UserName = email,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    GoogleId = googleSubject,
                    UserType = UserType.Admin,
                    AccountStatus = AccountLifecycleStatus.Active,
                    LastLoginAt = DateTime.UtcNow,
                };

                var createResult = await userManager.CreateAsync(user);
                if (!createResult.Succeeded)
                {
                    throw new InvalidOperationException("Unable to create admin user account.");
                }
            }
            else if (!string.IsNullOrWhiteSpace(user.GoogleId) &&
                     !string.Equals(user.GoogleId, googleSubject, StringComparison.Ordinal))
            {
                return null;
            }

            user.GoogleId = googleSubject;
            user.EmailConfirmed = emailVerified;
            user.UserType = UserType.Admin;
            user.AccountStatus = AccountLifecycleStatus.Active;
            user.LastLoginAt = DateTime.UtcNow;
            await userManager.UpdateAsync(user);
            await this.EnsureAdminRole(user);

            access.UserId = user.Id;
            access.Status = AdminAccessStatus.Active;
            access.ActivatedAt ??= DateTime.UtcNow;
            access.UpdatedUser = user.Id;
            access.UpdatedDate = DateTime.UtcNow;

            await this.EnsureAdminProfile(user.Id, access.Role, cancellationToken);
            await unitOfWork.AdminAccessRepository.CreateAsync(access, access.Id, cancellationToken);
            await unitOfWork.Commit(cancellationToken);

            return user;
        }

        /// <summary>
        /// Returns all admin access records ordered by email. Requires the caller to be an admin.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The full list of admin access entries, or a forbidden response for non-admins.</returns>
        public async Task<ResponseDto<AdminAccessListResponseDto>> GetAdmins(CancellationToken cancellationToken = default)
        {
            if (!await this.IsCurrentAdmin())
            {
                return new ResponseDto<AdminAccessListResponseDto> { Validation = CustomValidation.Forbidden };
            }

            var admins = await unitOfWork.AdminAccessRepository.GetAllAsync(asNoTracking: true);

            return new ResponseDto<AdminAccessListResponseDto>
            {
                Data = new AdminAccessListResponseDto
                {
                    Admins = admins.OrderBy(item => item.Email).Select(MapAdmin).ToList(),
                },
                Validation = CustomValidation.Successful,
            };
        }

        /// <summary>
        /// Returns all application users ordered by email or username. Requires the caller to be an admin.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The full list of platform users, or a forbidden response for non-admins.</returns>
        public async Task<ResponseDto<AdminPlatformUserListResponseDto>> GetPlatformUsers(CancellationToken cancellationToken = default)
        {
            if (!await this.IsCurrentAdmin())
            {
                return new ResponseDto<AdminPlatformUserListResponseDto> { Validation = CustomValidation.Forbidden };
            }

            var users = await unitOfWork.ApplicationUserRepository.GetAllAsync(
                include: query => query
                    .Include(user => user.Profile)
                    .Include(user => user.EmployerProfile)
                    .Include(user => user.AdminProfile),
                asNoTracking: true);

            var mappedUsers = users
                .OrderBy(user => user.Email ?? user.UserName)
                .ThenBy(user => user.Id)
                .Select(MapPlatformUser)
                .ToList();

            return new ResponseDto<AdminPlatformUserListResponseDto>
            {
                Data = new AdminPlatformUserListResponseDto
                {
                    Count = mappedUsers.Count,
                    Users = mappedUsers,
                },
                Validation = CustomValidation.Successful,
            };
        }

        /// <summary>
        /// Invites or re-activates an admin by email, assigning the specified role and creating an Identity user if one does not yet exist.
        /// </summary>
        /// <param name="request">The invitation details including email and role.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The created or updated admin access record.</returns>
        public async Task<ResponseDto<AdminAccessDto>> CreateAdmin(CreateAdminAccessRequestDto request, CancellationToken cancellationToken = default)
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser == null || currentUser.UserType != UserType.Admin)
            {
                return new ResponseDto<AdminAccessDto> { Validation = CustomValidation.Forbidden };
            }

            var normalizedEmail = NormalizeEmail(request.Email);
            var existing = await unitOfWork.AdminAccessRepository.GetAsync(item => item.NormalizedEmail == normalizedEmail);
            if (existing != null && existing.Status != AdminAccessStatus.Revoked && existing.IsActive)
            {
                return new ResponseDto<AdminAccessDto> { Validation = CustomValidation.Conflict };
            }

            var role = ParseRole(request.Role);
            var user = await userManager.FindByEmailAsync(request.Email);
            var access = existing ?? new AdminAccessEntity
            {
                Email = request.Email,
                NormalizedEmail = normalizedEmail,
                InvitedAt = DateTime.UtcNow,
                InvitedByAdminId = currentUser.Id,
                CreatedUser = currentUser.Id,
                CreatedDate = DateTime.UtcNow,
                IsActive = true,
            };

            access.Email = request.Email;
            access.NormalizedEmail = normalizedEmail;
            access.UserId = user?.Id;
            access.Role = role;
            access.Status = AdminAccessStatus.Pending;
            access.RevokedAt = null;
            access.RevokedByAdminId = null;
            access.RevocationReason = string.Empty;
            access.UpdatedUser = currentUser.Id;
            access.UpdatedDate = DateTime.UtcNow;
            access.IsActive = true;

            await unitOfWork.ExecuteInTransactionAsync(
                async () =>
            {
                if (user != null)
                {
                    user.UserType = UserType.Admin;
                    user.AccountStatus = AccountLifecycleStatus.Active;
                    await userManager.UpdateAsync(user);
                    await this.EnsureAdminRole(user);
                    await this.EnsureAdminProfile(user.Id, role, cancellationToken);
                }

                await unitOfWork.AdminAccessRepository.CreateAsync(access, access.Id, cancellationToken);
                await this.AddAudit(currentUser.Id, "AdminAccessCreated", "AdminAccess", access.Id.ToString(), request.Email, cancellationToken);
            },
                cancellationToken);

            return new ResponseDto<AdminAccessDto> { Data = MapAdmin(access), Validation = CustomValidation.Successful };
        }

        /// <summary>
        /// Updates the role of an existing active admin access record and synchronises the admin profile permissions.
        /// </summary>
        /// <param name="adminAccessId">The ID of the admin access record to update.</param>
        /// <param name="request">The updated role information.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated admin access record.</returns>
        public async Task<ResponseDto<AdminAccessDto>> UpdateAdmin(int adminAccessId, UpdateAdminAccessRequestDto request, CancellationToken cancellationToken = default)
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser == null || currentUser.UserType != UserType.Admin)
            {
                return new ResponseDto<AdminAccessDto> { Validation = CustomValidation.Forbidden };
            }

            var access = await unitOfWork.AdminAccessRepository.GetAsync(item => item.Id == adminAccessId);
            if (access == null || access.Status == AdminAccessStatus.Revoked)
            {
                return new ResponseDto<AdminAccessDto> { Validation = CustomValidation.NotFound };
            }

            var role = ParseRole(request.Role);
            access.Role = role;
            access.UpdatedUser = currentUser.Id;
            access.UpdatedDate = DateTime.UtcNow;

            await unitOfWork.ExecuteInTransactionAsync(
                async () =>
            {
                if (!string.IsNullOrWhiteSpace(access.UserId))
                {
                    await this.EnsureAdminProfile(access.UserId, role, cancellationToken);
                }

                await unitOfWork.AdminAccessRepository.CreateAsync(access, access.Id, cancellationToken);
                await this.AddAudit(currentUser.Id, "AdminAccessUpdated", "AdminAccess", access.Id.ToString(), role.ToString(), cancellationToken);
            },
                cancellationToken);

            return new ResponseDto<AdminAccessDto> { Data = MapAdmin(access), Validation = CustomValidation.Successful };
        }

        /// <summary>
        /// Revokes an admin's access, removes the admin role from their Identity account, and blocks future login. Prevents revoking the last super-admin.
        /// </summary>
        /// <param name="adminAccessId">The ID of the admin access record to revoke.</param>
        /// <param name="request">The revocation reason details.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The revoked admin access record.</returns>
        public async Task<ResponseDto<AdminAccessDto>> RevokeAdmin(int adminAccessId, RevokeAdminAccessRequestDto request, CancellationToken cancellationToken = default)
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser == null || currentUser.UserType != UserType.Admin)
            {
                return new ResponseDto<AdminAccessDto> { Validation = CustomValidation.Forbidden };
            }

            var access = await unitOfWork.AdminAccessRepository.GetAsync(item => item.Id == adminAccessId);
            if (access == null || access.Status == AdminAccessStatus.Revoked)
            {
                return new ResponseDto<AdminAccessDto> { Validation = CustomValidation.NotFound };
            }

            if (access.Role == AdminAccessRole.SuperAdmin && await this.IsLastActiveSuperAdmin(access.Id))
            {
                return new ResponseDto<AdminAccessDto> { Validation = CustomValidation.Conflict };
            }

            access.Status = AdminAccessStatus.Revoked;
            access.IsActive = false;
            access.RevokedAt = DateTime.UtcNow;
            access.RevokedByAdminId = currentUser.Id;
            access.RevocationReason = request.Reason;
            access.UpdatedUser = currentUser.Id;
            access.UpdatedDate = DateTime.UtcNow;

            await unitOfWork.ExecuteInTransactionAsync(
                async () =>
            {
                if (!string.IsNullOrWhiteSpace(access.UserId))
                {
                    var user = await userManager.FindByIdAsync(access.UserId);
                    if (user != null && await userManager.IsInRoleAsync(user, UserType.Admin.ToString()))
                    {
                        await userManager.RemoveFromRoleAsync(user, UserType.Admin.ToString());
                    }
                }

                await unitOfWork.AdminAccessRepository.CreateAsync(access, access.Id, cancellationToken);
                await this.AddAudit(currentUser.Id, "AdminAccessRevoked", "AdminAccess", access.Id.ToString(), request.Reason, cancellationToken);
            },
                cancellationToken);

            return new ResponseDto<AdminAccessDto> { Data = MapAdmin(access), Validation = CustomValidation.Successful };
        }

        private static AdminAccessDto MapAdmin(AdminAccessEntity access)
        {
            return new AdminAccessDto
            {
                Id = access.Id,
                Email = access.Email,
                UserId = access.UserId ?? string.Empty,
                Role = access.Role.ToString(),
                Status = access.Status.ToString(),
                InvitedByAdminId = access.InvitedByAdminId ?? string.Empty,
                InvitedAt = access.InvitedAt,
                ActivatedAt = access.ActivatedAt,
                RevokedAt = access.RevokedAt,
                RevokedByAdminId = access.RevokedByAdminId ?? string.Empty,
                RevocationReason = access.RevocationReason,
                IsActive = access.IsActive,
            };
        }

        private static AdminPlatformUserDto MapPlatformUser(ApplicationUserEntity user)
        {
            return new AdminPlatformUserDto
            {
                Id = user.Id,
                Email = user.Email ?? string.Empty,
                UserName = user.UserName ?? string.Empty,
                PhoneNumber = user.PhoneNumber ?? string.Empty,
                UserType = user.UserType.ToString(),
                AccountStatus = user.AccountStatus.ToString(),
                EmailConfirmed = user.EmailConfirmed,
                PhoneNumberConfirmed = user.PhoneNumberConfirmed,
                LockoutEnabled = user.LockoutEnabled,
                LockoutEnd = user.LockoutEnd,
                AccessFailedCount = user.AccessFailedCount,
                LastLoginAt = user.LastLoginAt,
                SuspendedAt = user.SuspendedAt,
                SuspendedReason = user.SuspendedReason,
                DeletedAt = user.DeletedAt,
                WorkerProfileId = user.Profile?.Id,
                EmployerProfileId = user.EmployerProfile?.Id,
                AdminProfileId = user.AdminProfile?.Id,
            };
        }

        private static AdminAccessRole ParseRole(string role)
        {
            return Enum.TryParse<AdminAccessRole>(role, true, out var parsed)
                ? parsed
                : throw new ArgumentOutOfRangeException(nameof(role), "Invalid admin role.");
        }

        private static string NormalizeEmail(string email)
        {
            return email.Trim().ToUpperInvariant();
        }

        private async Task EnsureAdminRole(ApplicationUserEntity user)
        {
            var role = UserType.Admin.ToString();
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole { Name = role });
            }

            if (!await userManager.IsInRoleAsync(user, role))
            {
                await userManager.AddToRoleAsync(user, role);
            }
        }

        private async Task EnsureAdminProfile(string userId, AdminAccessRole role, CancellationToken cancellationToken)
        {
            var adminProfile = await unitOfWork.AdminProfileRepository.GetAsync(profile => profile.UserId == userId);
            if (adminProfile == null)
            {
                adminProfile = new AdminProfileEntity
                {
                    UserId = userId,
                    CanVerifyProfiles = role is AdminAccessRole.SuperAdmin or AdminAccessRole.VerificationAdmin,
                    CanManageUsers = role == AdminAccessRole.SuperAdmin,
                    CanViewReports = role is AdminAccessRole.SuperAdmin or AdminAccessRole.PaymentAdmin,
                    CreatedUser = userId,
                    CreatedDate = DateTime.UtcNow,
                    IsActive = true,
                };

                await unitOfWork.AdminProfileRepository.CreateAsync(adminProfile, 0, cancellationToken);
            }
            else
            {
                adminProfile.CanVerifyProfiles = role is AdminAccessRole.SuperAdmin or AdminAccessRole.VerificationAdmin;
                adminProfile.CanManageUsers = role == AdminAccessRole.SuperAdmin;
                adminProfile.CanViewReports = role is AdminAccessRole.SuperAdmin or AdminAccessRole.PaymentAdmin;
                adminProfile.UpdatedUser = userId;
                adminProfile.UpdatedDate = DateTime.UtcNow;
                await unitOfWork.AdminProfileRepository.CreateAsync(adminProfile, adminProfile.Id, cancellationToken);
            }
        }

        private async Task AddAudit(string adminUserId, string action, string targetType, string targetId, string notes, CancellationToken cancellationToken)
        {
            await unitOfWork.AdminAuditLogRepository.CreateAsync(
                new AdminAuditLogEntity
                {
                    AdminUserId = adminUserId,
                    Action = action,
                    TargetType = targetType,
                    TargetId = targetId,
                    Notes = notes,
                    CreatedUser = adminUserId,
                    CreatedDate = DateTime.UtcNow,
                    IsActive = true,
                },
                0,
                cancellationToken);
        }

        private async Task<bool> IsCurrentAdmin()
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            return currentUser?.UserType == UserType.Admin;
        }

        private bool IsBootstrapEmail(string normalizedEmail)
        {
            return options.Value.Admin.BootstrapEmails.Any(email => normalizedEmail == NormalizeEmail(email));
        }

        private async Task<bool> IsLastActiveSuperAdmin(int excludingAdminAccessId)
        {
            var superAdmins = await unitOfWork.AdminAccessRepository.GetAllAsync(
                item => item.Id != excludingAdminAccessId &&
                        item.Role == AdminAccessRole.SuperAdmin &&
                        item.Status == AdminAccessStatus.Active &&
                        item.IsActive,
                asNoTracking: true);

            return superAdmins.Count == 0;
        }
    }
}
