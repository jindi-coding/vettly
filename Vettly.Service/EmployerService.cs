// <copyright file="EmployerService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;
    using Vettly.Dto;
    using Vettly.Dto.Response;
    using Vettly.Entities;
    using Vettly.Entities.Account;
    using Vettly.Enums;
    using Vettly.Interface.Common;
    using Vettly.Interface.Services;
    using Vettly.Utilities;

    /// <summary>
    /// Enforces employer marketplace access and worker data privacy boundaries.
    /// </summary>
    internal class EmployerService(ILogger<EmployerService> logger, IUnitOfWork unitOfWork) : IEmployerService
    {
        private const string SubscriptionRequiredReason = "An active subscription is required to access this feature.";
        private const string ProfileRequiredReason = "Complete your profile to access this feature.";
        private const string SuspendedReason = "Your account has been suspended. Contact support to resolve this.";

        /// <inheritdoc/>
        public EmployerAccessResponseDto EvaluateAccess(EmployerProfileEntity? profile)
        {
            if (profile == null)
            {
                return BuildNoProfileAccess();
            }

            if (profile.LifecycleStatus == EmployerLifecycleStatus.Suspended)
            {
                return BuildSuspendedAccess(profile);
            }

            var hasCompanyProfile = HasCompletedCompanyProfile(profile);
            var hasActiveSubscription = profile.Subscriptions.Any(s => s.IsCurrentlyActive)
                                       || profile.EmployerSubscriptions.Any(s => s.IsCurrentlyActive);
            var hasHiringAccess = hasCompanyProfile && hasActiveSubscription;
            var subscriptionStatus = ResolveSubscriptionStatus(profile, hasActiveSubscription);

            if (!hasCompanyProfile)
            {
                return BuildNoProfileAccess(subscriptionStatus);
            }

            if (!hasActiveSubscription)
            {
                return BuildBrowsingAccess(subscriptionStatus);
            }

            return BuildFullAccess(subscriptionStatus);
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<EmployerAccessResponseDto>> GetAccess(CancellationToken cancellationToken = default)
        {
            var profile = await this.GetCurrentEmployerProfile(asNoTracking: true);

            return new ResponseDto<EmployerAccessResponseDto>
            {
                Data = this.EvaluateAccess(profile),
                Validation = CustomValidation.Successful,
            };
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<List<EmployerWorkerProfileSummaryDto>>> GetVisibleWorkers(CancellationToken cancellationToken = default)
        {
            try
            {
                var employerProfile = await this.GetCurrentEmployerProfile(asNoTracking: true);
                if (employerProfile == null)
                {
                    return new ResponseDto<List<EmployerWorkerProfileSummaryDto>> { Validation = CustomValidation.NotFound };
                }

                var access = this.EvaluateAccess(employerProfile);
                if (!access.CanBrowseWorkers)
                {
                    return new ResponseDto<List<EmployerWorkerProfileSummaryDto>>
                    {
                        Data = [],
                        Validation = CustomValidation.Forbidden,
                    };
                }

                var individualAccess = await this.ValidateIndividualEmployerWorkerAccess(employerProfile);
                if (individualAccess != null)
                {
                    return new ResponseDto<List<EmployerWorkerProfileSummaryDto>>
                    {
                        Data = [],
                        Validation = individualAccess,
                    };
                }

                var workers = await unitOfWork.ProfileRepository.GetAllAsync(
                    x => x.IsVisible && x.WorkerStatus == WorkerStatus.Verified,
                    include: x => x.Include(profile => profile.User),
                    asNoTracking: true);

                return new ResponseDto<List<EmployerWorkerProfileSummaryDto>>
                {
                    Data = workers.Select(worker => MapWorker(worker, access.CanViewWorkerContactDetails)).ToList(),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while loading employer-visible workers.");
                return new ResponseDto<List<EmployerWorkerProfileSummaryDto>> { Validation = CustomValidation.InternalServerError };
            }
        }

        private static bool HasApprovedCheck(IEnumerable<VerificationRequestEntity> requests, VerificationCheckType checkType)
        {
            return requests.Any(request =>
                request.CheckType == checkType &&
                request.Status is VerificationStatus.Approved or VerificationStatus.Verified &&
                (!request.ExpiresAt.HasValue || request.ExpiresAt.Value > DateTime.UtcNow));
        }

        private static ValidationMessage Forbidden(string reason, string nextAction)
        {
            return new ValidationMessage
            {
                Code = 403,
                Messages = [reason, $"nextAction:{nextAction}"],
            };
        }

        /// <summary>
        /// Determines whether the employer profile contains enough company or individual data to be considered complete.
        /// </summary>
        /// <param name="profile">The employer profile entity to evaluate.</param>
        /// <returns><c>true</c> when all required fields for the employer type are populated.</returns>
        private static bool HasCompletedCompanyProfile(EmployerProfileEntity profile)
        {
            if (profile.EmployerType == EmployerType.Individual)
            {
                return !string.IsNullOrWhiteSpace(profile.FirstName) &&
                       !string.IsNullOrWhiteSpace(profile.LastName) &&
                       !string.IsNullOrWhiteSpace(profile.PhoneNumber) &&
                       !string.IsNullOrWhiteSpace(profile.Email) &&
                       !string.IsNullOrWhiteSpace(profile.Address);
            }

            return !string.IsNullOrWhiteSpace(profile.CompanyName) &&
                   !string.IsNullOrWhiteSpace(profile.RegistrationNumber) &&
                   !string.IsNullOrWhiteSpace(profile.CompanyEmail) &&
                   !string.IsNullOrWhiteSpace(profile.CompanyPhone) &&
                   !string.IsNullOrWhiteSpace(profile.CompanyAddress);
        }

        /// <summary>Returns a human-readable subscription status string based on the profile's subscription history.</summary>
        /// <param name="profile">The employer profile entity.</param>
        /// <param name="hasActiveSubscription">Whether the employer currently has an active subscription.</param>
        /// <returns>"Active", "Expired", or "None".</returns>
        private static string ResolveSubscriptionStatus(EmployerProfileEntity profile, bool hasActiveSubscription)
        {
            if (hasActiveSubscription)
            {
                return "Active";
            }

            return profile.Subscriptions.Count > 0 || profile.EmployerSubscriptions.Count > 0 ? "Expired" : "None";
        }

        private static EmployerAccessResponseDto BuildNoProfileAccess(string subscriptionStatus = "None")
        {
            var blocked = AllActions(ProfileRequiredReason);

            return new EmployerAccessResponseDto
            {
                AccessLevel = "None",
                SubscriptionStatus = subscriptionStatus,
                AllowedActions = [],
                BlockedActions = blocked,
                NextStep = new EmployerAccessActionDto
                {
                    Key = "setup_profile",
                    Label = "Complete your profile",
                    Href = "/employer/profile",
                },
                HasCompanyProfile = false,
                HasActiveSubscription = false,
                CanBrowseWorkers = false,
                CanViewWorkerContactDetails = false,
                HasHiringAccess = false,
            };
        }

        private static EmployerAccessResponseDto BuildBrowsingAccess(string subscriptionStatus)
        {
            return new EmployerAccessResponseDto
            {
                AccessLevel = "Browsing",
                SubscriptionStatus = subscriptionStatus,
                AllowedActions =
                [
                    BrowseWorkersAction(),
                ],
                BlockedActions =
                [
                    ViewWorkerDetailsAction(SubscriptionRequiredReason),
                    SendHireRequestAction(SubscriptionRequiredReason),
                    UnlockWorkerAction(SubscriptionRequiredReason),
                ],
                NextStep = new EmployerAccessActionDto
                {
                    Key = "setup_subscription",
                    Label = "Set up subscription",
                    Href = "/employer/billing",
                },
                HasCompanyProfile = true,
                HasActiveSubscription = false,
                CanBrowseWorkers = true,
                CanViewWorkerContactDetails = false,
                HasHiringAccess = false,
            };
        }

        private static EmployerAccessResponseDto BuildFullAccess(string subscriptionStatus)
        {
            return new EmployerAccessResponseDto
            {
                AccessLevel = "Full",
                SubscriptionStatus = subscriptionStatus,
                AllowedActions =
                [
                    BrowseWorkersAction(),
                    ViewWorkerDetailsAction(),
                    SendHireRequestAction(),
                    UnlockWorkerAction(),
                ],
                BlockedActions = [],
                NextStep = null,
                HasCompanyProfile = true,
                HasActiveSubscription = true,
                CanBrowseWorkers = true,
                CanViewWorkerContactDetails = true,
                HasHiringAccess = true,
            };
        }

        private static EmployerAccessResponseDto BuildSuspendedAccess(EmployerProfileEntity profile)
        {
            var subscriptionStatus = ResolveSubscriptionStatus(
                profile,
                profile.Subscriptions.Any(s => s.IsCurrentlyActive) || profile.EmployerSubscriptions.Any(s => s.IsCurrentlyActive));

            return new EmployerAccessResponseDto
            {
                AccessLevel = "Suspended",
                SubscriptionStatus = subscriptionStatus,
                AllowedActions = [],
                BlockedActions = AllActions(SuspendedReason),
                NextStep = null,
                HasCompanyProfile = false,
                HasActiveSubscription = false,
                CanBrowseWorkers = false,
                CanViewWorkerContactDetails = false,
                HasHiringAccess = false,
            };
        }

        private static List<EmployerAccessActionDto> AllActions(string reason)
        {
            return
            [
                BrowseWorkersAction(reason),
                ViewWorkerDetailsAction(reason),
                SendHireRequestAction(reason),
                UnlockWorkerAction(reason),
            ];
        }

        private static EmployerAccessActionDto BrowseWorkersAction(string? reason = null) => new()
        {
            Key = "browse_workers",
            Label = "Browse Workers",
            Description = "Search and view available worker profiles.",
            Href = "/employer/search",
            Reason = reason,
        };

        private static EmployerAccessActionDto ViewWorkerDetailsAction(string? reason = null) => new()
        {
            Key = "view_worker_details",
            Label = "View Worker Details",
            Description = "Access full contact information and verified details for workers.",
            Reason = reason,
        };

        private static EmployerAccessActionDto SendHireRequestAction(string? reason = null) => new()
        {
            Key = "send_hire_request",
            Label = "Send Hire Requests",
            Description = "Contact workers and initiate the hiring process.",
            Reason = reason,
        };

        private static EmployerAccessActionDto UnlockWorkerAction(string? reason = null) => new()
        {
            Key = "unlock_worker",
            Label = "Unlock Worker Profiles",
            Description = "Unlock individual worker profiles to view their contact details.",
            Reason = reason,
        };

        private static EmployerWorkerProfileSummaryDto MapWorker(WorkerProfileEntity worker, bool canViewContactDetails)
        {
            return new EmployerWorkerProfileSummaryDto
            {
                ProfileId = worker.Id,
                DisplayName = canViewContactDetails ? $"{worker.FirstName} {worker.LastName}".Trim() : worker.FirstName,
                FirstName = worker.FirstName,
                LastName = canViewContactDetails ? worker.LastName : string.Empty,
                Email = canViewContactDetails ? worker.User.Email ?? string.Empty : string.Empty,
                PhoneNumber = canViewContactDetails ? worker.User.PhoneNumber ?? string.Empty : string.Empty,
                WorkerStatus = worker.WorkerStatus,
                CompletenessPercentage = worker.CompletenessPercentage,
                CanViewContactDetails = canViewContactDetails,
            };
        }

        /// <summary>
        /// Retrieves the employer profile for the authenticated user, including subscriptions for access evaluation.
        /// </summary>
        /// <param name="asNoTracking">Whether to load without EF change tracking.</param>
        /// <returns>The employer profile, or <c>null</c> if the user is not an employer or has no profile.</returns>
        private async Task<EmployerProfileEntity?> GetCurrentEmployerProfile(bool asNoTracking)
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser == null || currentUser.UserType != UserType.Employer)
            {
                return null;
            }

            return await unitOfWork.EmployerProfileRepository.GetAsync(
                x => x.UserId == currentUser.Id,
                include: x => x.Include(profile => profile.Subscriptions)
                                .Include(profile => profile.EmployerSubscriptions),
                asNoTracking: asNoTracking);
        }

        private async Task<ValidationMessage?> ValidateIndividualEmployerWorkerAccess(EmployerProfileEntity employerProfile)
        {
            if (employerProfile.EmployerType != EmployerType.Individual)
            {
                return null;
            }

            var hasActiveSubscription = employerProfile.Subscriptions.Any(subscription => subscription.IsCurrentlyActive) ||
                employerProfile.EmployerSubscriptions.Any(subscription => subscription.IsCurrentlyActive);
            if (!hasActiveSubscription)
            {
                return Forbidden("Complete payment or activate your subscription before viewing workers.", "setup_subscription");
            }

            var requests = await unitOfWork.VerificationRequestRepository.GetAllAsync(
                request => request.SubjectType == VerificationSubjectType.EmployerIndividual &&
                    request.SubjectId == employerProfile.Id &&
                    request.VerificationType == VerificationType.Identity &&
                    (request.CheckType == VerificationCheckType.SAID ||
                        request.CheckType == VerificationCheckType.FaceMatch),
                asNoTracking: true);

            return HasApprovedCheck(requests, VerificationCheckType.SAID) &&
                HasApprovedCheck(requests, VerificationCheckType.FaceMatch)
                    ? null
                    : Forbidden("Complete individual identity verification before viewing workers.", "complete_individual_identity_verification");
        }
    }
}
