// <copyright file="VerificationCheckConfigurationService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;
    using Vettly.Entities;
    using Vettly.Enums;
    using Vettly.Interface.Common;
    using Vettly.Interface.Repositories;
    using Vettly.Interface.Services;
    using Vettly.Utilities;

    internal sealed class VerificationCheckConfigurationService(
        IUnitOfWork unitOfWork,
        IVerificationCheckConfigurationRepository repository) : IVerificationCheckConfigurationService
    {
        public async Task<ResponseDto<List<VerificationCheckConfigurationResponseDto>>> GetAsync(
            VerificationSubjectType? subjectType = null,
            CancellationToken cancellationToken = default)
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser == null)
            {
                return new ResponseDto<List<VerificationCheckConfigurationResponseDto>> { Validation = CustomValidation.Unauthorized };
            }

            if (currentUser.UserType != UserType.Admin)
            {
                return new ResponseDto<List<VerificationCheckConfigurationResponseDto>> { Validation = CustomValidation.Forbidden };
            }

            var configs = await repository.GetAllAsync(
                config => config.IsActive && (!subjectType.HasValue || config.SubjectType == subjectType.Value),
                asNoTracking: true);

            return new ResponseDto<List<VerificationCheckConfigurationResponseDto>>
            {
                Data = configs
                    .OrderBy(config => config.SubjectType)
                    .ThenBy(config => config.DisplayOrder)
                    .Select(Map)
                    .ToList(),
                Validation = CustomValidation.Successful,
            };
        }

        public async Task<ResponseDto<VerificationCheckConfigurationResponseDto>> CreateAsync(
            VerificationCheckConfigurationRequestDto request,
            CancellationToken cancellationToken = default)
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser == null)
            {
                return new ResponseDto<VerificationCheckConfigurationResponseDto> { Validation = CustomValidation.Unauthorized };
            }

            if (currentUser.UserType != UserType.Admin)
            {
                return new ResponseDto<VerificationCheckConfigurationResponseDto> { Validation = CustomValidation.Forbidden };
            }

            if (IsDirectorIdentityConfiguration(request))
            {
                return BadRequest("Director identity verification configuration has been removed.");
            }

            var existing = await repository.GetBySubjectAndCheckAsync(request.SubjectType, request.CheckType, cancellationToken);
            if (existing != null)
            {
                return new ResponseDto<VerificationCheckConfigurationResponseDto> { Validation = CustomValidation.Conflict };
            }

            var entity = new VerificationCheckConfigurationEntity
            {
                CreatedUser = currentUser.Id,
                CreatedDate = DateTime.UtcNow,
            };
            Apply(entity, request, currentUser.Id);

            await repository.CreateAsync(entity, 0, cancellationToken);
            await unitOfWork.Commit(cancellationToken);

            return new ResponseDto<VerificationCheckConfigurationResponseDto>
            {
                Data = Map(entity),
                Validation = CustomValidation.Created,
            };
        }

        public async Task<ResponseDto<VerificationCheckConfigurationResponseDto>> UpdateAsync(
            int id,
            VerificationCheckConfigurationRequestDto request,
            CancellationToken cancellationToken = default)
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser == null)
            {
                return new ResponseDto<VerificationCheckConfigurationResponseDto> { Validation = CustomValidation.Unauthorized };
            }

            if (currentUser.UserType != UserType.Admin)
            {
                return new ResponseDto<VerificationCheckConfigurationResponseDto> { Validation = CustomValidation.Forbidden };
            }

            var entity = await repository.GetAsync(config => config.Id == id && config.IsActive);
            if (entity == null)
            {
                return new ResponseDto<VerificationCheckConfigurationResponseDto> { Validation = CustomValidation.NotFound };
            }

            if (IsDirectorIdentityConfiguration(request))
            {
                return BadRequest("Director identity verification configuration has been removed.");
            }

            Apply(entity, request, currentUser.Id);
            await unitOfWork.Commit(cancellationToken);

            return new ResponseDto<VerificationCheckConfigurationResponseDto>
            {
                Data = Map(entity),
                Validation = CustomValidation.Successful,
            };
        }

        public async Task<ResponseDto<VerificationCheckConfigurationResponseDto>> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser == null)
            {
                return new ResponseDto<VerificationCheckConfigurationResponseDto> { Validation = CustomValidation.Unauthorized };
            }

            if (currentUser.UserType != UserType.Admin)
            {
                return new ResponseDto<VerificationCheckConfigurationResponseDto> { Validation = CustomValidation.Forbidden };
            }

            var entity = await repository.GetAsync(config => config.Id == id && config.IsActive);
            if (entity == null)
            {
                return new ResponseDto<VerificationCheckConfigurationResponseDto> { Validation = CustomValidation.NotFound };
            }

            entity.IsActive = false;
            entity.IsEnabled = false;
            entity.UpdatedUser = currentUser.Id;
            entity.UpdatedDate = DateTime.UtcNow;
            await unitOfWork.Commit(cancellationToken);

            return new ResponseDto<VerificationCheckConfigurationResponseDto>
            {
                Data = Map(entity),
                Validation = CustomValidation.Successful,
            };
        }

        private static void Apply(VerificationCheckConfigurationEntity entity, VerificationCheckConfigurationRequestDto request, string userId)
        {
            entity.SubjectType = request.SubjectType;
            entity.CheckType = request.CheckType;
            entity.ProviderType = request.ProviderType;
            entity.ProviderReportType = request.ProviderReportType.Trim();
            entity.DisplayLabel = request.DisplayLabel.Trim();
            entity.IsEnabled = request.IsEnabled;
            entity.IsRequired = request.IsRequired;
            entity.DisplayOrder = request.DisplayOrder;
            entity.FreshnessDays = request.FreshnessDays;
            entity.MaxRetries = request.MaxRetries;
            entity.CooldownSeconds = request.CooldownSeconds;
            entity.RequiresCompanyDocumentsSubmitted = request.RequiresCompanyDocumentsSubmitted;
            entity.IsBillable = request.IsBillable;
            entity.UpdatedUser = userId;
            entity.UpdatedDate = DateTime.UtcNow;
        }

        private static bool IsDirectorIdentityConfiguration(VerificationCheckConfigurationRequestDto request)
        {
            return request.SubjectType == VerificationSubjectType.EmployerCompanyDirector ||
                request.CheckType == VerificationCheckType.CipcDirectorSearch;
        }

        private static ResponseDto<VerificationCheckConfigurationResponseDto> BadRequest(string message)
        {
            return new ResponseDto<VerificationCheckConfigurationResponseDto>
            {
                Validation = new ValidationMessage
                {
                    Code = CustomValidation.BadRequest.Code,
                    Messages = [message],
                },
            };
        }

        private static VerificationCheckConfigurationResponseDto Map(VerificationCheckConfigurationEntity entity)
        {
            return new VerificationCheckConfigurationResponseDto
            {
                Id = entity.Id,
                SubjectType = entity.SubjectType,
                CheckType = entity.CheckType,
                ProviderType = entity.ProviderType,
                ProviderReportType = entity.ProviderReportType,
                DisplayLabel = entity.DisplayLabel,
                IsEnabled = entity.IsEnabled,
                IsRequired = entity.IsRequired,
                DisplayOrder = entity.DisplayOrder,
                FreshnessDays = entity.FreshnessDays,
                MaxRetries = entity.MaxRetries,
                CooldownSeconds = entity.CooldownSeconds,
                RequiresCompanyDocumentsSubmitted = entity.RequiresCompanyDocumentsSubmitted,
                IsBillable = entity.IsBillable,
                CreatedDate = entity.CreatedDate,
                UpdatedDate = entity.UpdatedDate,
            };
        }
    }
}
