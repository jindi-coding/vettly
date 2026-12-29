// <copyright file="VerificationConsentService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using Mapster;
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;
    using Vettly.Entities;
    using Vettly.Enums;
    using Vettly.Interface.Common;
    using Vettly.Interface.Services;
    using Vettly.Utilities;

    internal class VerificationConsentService(IUnitOfWork unitOfWork, IVerificationAuditService auditService) : IVerificationConsentService
    {
        public async Task<ResponseDto<VerificationConsentResponseDto>> CaptureConsentAsync(
            VerificationConsentRequestDto request,
            string userIp,
            string userAgent,
            CancellationToken cancellationToken = default)
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser == null)
            {
                return new ResponseDto<VerificationConsentResponseDto> { Validation = CustomValidation.Unauthorized };
            }

            if (!await this.IsSubjectAccessible(currentUser, request.SubjectType, request.SubjectId))
            {
                return new ResponseDto<VerificationConsentResponseDto> { Validation = CustomValidation.Forbidden };
            }

            VerificationConsentEntity? consent = null;
            await unitOfWork.ExecuteInTransactionAsync(
                async () =>
            {
                consent = new VerificationConsentEntity
                {
                    SubjectType = request.SubjectType,
                    SubjectId = request.SubjectId,
                    VerificationType = request.VerificationType,
                    ConsentType = request.ConsentType,
                    ConsentDate = DateTime.UtcNow,
                    UserIp = userIp,
                    UserAgent = userAgent,
                    TermsVersion = request.TermsVersion,
                    ConsentReference = $"vfy-consent-{Guid.NewGuid():N}",
                    CreatedUser = currentUser.Id,
                    CreatedDate = DateTime.UtcNow,
                };

                await unitOfWork.VerificationConsentRepository.CreateAsync(consent, 0, cancellationToken);
                await auditService.LogAsync(null, request.SubjectType, request.SubjectId, request.VerificationType, "ConsentCaptured", null, null, currentUser.Id, "Verification consent captured.", cancellationToken);
            },
                cancellationToken);

            return new ResponseDto<VerificationConsentResponseDto>
            {
                Data = consent!.Adapt<VerificationConsentResponseDto>(),
                Validation = CustomValidation.Created,
            };
        }

        private async Task<bool> IsSubjectAccessible(Vettly.Entities.Account.ApplicationUserEntity user, VerificationSubjectType subjectType, int subjectId)
        {
            if (user.UserType == UserType.Admin)
            {
                return true;
            }

            return subjectType switch
            {
                VerificationSubjectType.Worker => user.UserType == UserType.Worker && user.Profile?.Id == subjectId,
                VerificationSubjectType.EmployerIndividual or VerificationSubjectType.EmployerCompany =>
                    user.UserType == UserType.Employer && user.EmployerProfile?.Id == subjectId,
                VerificationSubjectType.Vehicle when user.UserType == UserType.Employer =>
                    await unitOfWork.VehicleRepository.GetAsync(x => x.Id == subjectId && x.EmployerProfileId == user.EmployerProfile!.Id, asNoTracking: true) != null,
                _ => false,
            };
        }
    }
}
