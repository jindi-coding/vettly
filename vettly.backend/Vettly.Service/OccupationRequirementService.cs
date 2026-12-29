// <copyright file="OccupationRequirementService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using System.Text.Json;
    using Mapster;
    using Microsoft.EntityFrameworkCore;
    using Vettly.Dto;
    using Vettly.Dto.Response;
    using Vettly.Entities;
    using Vettly.Enums;
    using Vettly.Interface.Common;
    using Vettly.Interface.Services;
    using Vettly.Utilities;

    /// <summary>
    /// Provides occupation verification requirement lookups for the worker and public endpoints.
    /// </summary>
    internal class OccupationRequirementService(
        IUnitOfWork unitOfWork,
        IWorkerReadinessService readinessService) : IOccupationRequirementService
    {
        private static readonly CertificationVerificationStatus[] UploadedCertificationStatuses =
        [
            CertificationVerificationStatus.Uploaded,
            CertificationVerificationStatus.UnderReview,
            CertificationVerificationStatus.Verified
        ];

        private static readonly string[] DriverLicenseCodes =
            ["drivers-license-code-8", "drivers-license-code-10", "drivers-license-code-14"];

        /// <inheritdoc/>
        public async Task<ResponseDto<List<OccupationRequirementResponseDto>>> GetByCategoryAsync(int categoryId)
        {
            var requirements = await unitOfWork.OccupationVerificationRequirements.GetByCategoryAsync(categoryId);

            return new ResponseDto<List<OccupationRequirementResponseDto>>
            {
                Data = requirements.Adapt<List<OccupationRequirementResponseDto>>(),
                Validation = CustomValidation.Successful,
            };
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<List<OccupationRequirementResponseDto>>> GetByOccupationAsync(int occupationId)
        {
            var requirements = await unitOfWork.OccupationVerificationRequirements.GetByOccupationAsync(occupationId);

            return new ResponseDto<List<OccupationRequirementResponseDto>>
            {
                Data = requirements.Adapt<List<OccupationRequirementResponseDto>>(),
                Validation = CustomValidation.Successful,
            };
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<WorkerRequirementsResponseDto>> GetForWorkerAsync()
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser == null)
            {
                return new ResponseDto<WorkerRequirementsResponseDto> { Validation = CustomValidation.Unauthorized };
            }

            var profile = await unitOfWork.ProfileRepository.GetAsync(
                p => p.UserId == currentUser.Id && p.IsActive);

            if (profile is null)
            {
                return new ResponseDto<WorkerRequirementsResponseDto> { Validation = CustomValidation.NotFound };
            }

            var profileOccupations = await unitOfWork.ProfileOccupationRepository.GetAllAsync(
                po => po.ProfileId == profile.Id && po.IsActive,
                include: q => q.Include(po => po.Occupation).ThenInclude(o => o.OccupationCategory),
                asNoTracking: true);

            int? categoryId = profileOccupations.Count > 0
                ? profileOccupations[0].Occupation.OccupationCategoryId
                : null;

            var occupationIds = profileOccupations.Select(po => po.OccupationId).ToList();

            List<OccupationRequirementResponseDto> allRequirements = [];
            List<CertificationTypeResponseDto> allCertTypes = [];

            if (categoryId.HasValue)
            {
                var requirements = await unitOfWork.OccupationVerificationRequirements
                    .GetForWorkerAsync(categoryId.Value, occupationIds);
                var certTypes = await unitOfWork.CertificationTypes
                    .GetForWorkerAsync(categoryId.Value, occupationIds);
                var capabilityProfiles = await unitOfWork.WorkerCapabilityRepository
                    .GetAllByWorkerAsync(profile.Id);
                var uploadedCertifications = await unitOfWork.WorkerCertificationRepository
                    .GetByWorkerAsync(profile.Id);
                var exactCertTypes = SelectExactCertificationTypes(
                    certTypes,
                    requirements,
                    capabilityProfiles,
                    categoryId.Value,
                    occupationIds,
                    uploadedCertifications);

                allRequirements = requirements.Adapt<List<OccupationRequirementResponseDto>>();
                allCertTypes = exactCertTypes;
            }

            var readiness = await readinessService.EvaluateAsync(profile.Id);
            var missingRequiredCertifications = allCertTypes
                .Where(certType => certType.RequirementLevel == OccupationRequirementLevel.Required.ToString() && !certType.IsUploaded)
                .Select(certType => certType.Name)
                .ToList();

            var missingMandatory = readiness.MissingMandatoryRequirements
                .Concat(missingRequiredCertifications)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            string? categoryName = profileOccupations.Count > 0
                ? profileOccupations[0].Occupation.OccupationCategory?.Name
                : null;

            var response = new WorkerRequirementsResponseDto
            {
                WorkerProfileId = profile.Id,
                OccupationCategoryId = categoryId,
                OccupationCategoryName = categoryName,
                OccupationIds = occupationIds,
                MandatoryRequirements = allRequirements.Where(r => r.IsMandatory).ToList(),
                RecommendedRequirements = allRequirements.Where(r => r.IsRecommended && !r.IsMandatory).ToList(),
                OptionalRequirements = allRequirements.Where(r => !r.IsMandatory && !r.IsRecommended).ToList(),
                RequiredCertificationTypes = allCertTypes.Where(ct => ct.RequirementLevel == OccupationRequirementLevel.Required.ToString()).ToList(),
                RecommendedCertificationTypes = allCertTypes.Where(ct => ct.RequirementLevel == OccupationRequirementLevel.Recommended.ToString()).ToList(),
                OptionalCertificationTypes = allCertTypes.Where(ct => ct.RequirementLevel == OccupationRequirementLevel.Optional.ToString()).ToList(),
                MissingMandatory = missingMandatory,
                CanSubmitForVerification = readiness.CanSubmitForVerification && missingRequiredCertifications.Count == 0,
            };

            return new ResponseDto<WorkerRequirementsResponseDto>
            {
                Data = response,
                Validation = CustomValidation.Successful,
            };
        }

        private static List<CertificationTypeResponseDto> SelectExactCertificationTypes(
            List<CertificationTypeEntity> certTypes,
            List<OccupationVerificationRequirementEntity> requirements,
            List<WorkerCapabilityProfileEntity> capabilityProfiles,
            int categoryId,
            List<int> occupationIds,
            List<WorkerCertificationEntity> uploadedCertifications)
        {
            var selectedOccupationIds = occupationIds.ToHashSet();
            var requiredCodes = GetMappedCertificationCodes(requirements.Where(requirement => requirement.IsMandatory));
            requiredCodes.UnionWith(GetCapabilityCertificationCodes(capabilityProfiles));

            var recommendedCodes = GetMappedCertificationCodes(requirements.Where(requirement => requirement.IsRecommended && !requirement.IsMandatory));
            var selectedCodes = new HashSet<string>(requiredCodes, StringComparer.OrdinalIgnoreCase);
            selectedCodes.UnionWith(recommendedCodes);

            var selectedLicense = DriverLicenseCodes.FirstOrDefault(selectedCodes.Contains);

            var latestUploadedByCode = uploadedCertifications
                .Where(certification => certification.IsActive)
                .GroupBy(certification => certification.CertificationTypeKey, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(
                    group => group.Key,
                    group => group.OrderByDescending(certification => certification.UploadedAt)
                        .ThenByDescending(certification => certification.Id)
                        .First(),
                    StringComparer.OrdinalIgnoreCase);

            return certTypes
                .Where(certType =>
                    (certType.OccupationId.HasValue && selectedOccupationIds.Contains(certType.OccupationId.Value)) ||
                    (certType.OccupationCategoryId == categoryId && certType.OccupationId is null) ||
                    selectedCodes.Contains(certType.Code))
                .Where(certType =>
                    selectedLicense is null ||
                    !DriverLicenseCodes.Contains(certType.Code, StringComparer.OrdinalIgnoreCase) ||
                    certType.Code.Equals(selectedLicense, StringComparison.OrdinalIgnoreCase))
                .GroupBy(certType => certType.Code, StringComparer.OrdinalIgnoreCase)
                .Select(group => group
                    .OrderByDescending(certType => certType.OccupationId.HasValue && selectedOccupationIds.Contains(certType.OccupationId.Value))
                    .ThenByDescending(certType => certType.OccupationCategoryId == categoryId)
                    .ThenBy(certType => certType.DisplayOrder)
                    .First())
                .Select(certType => MapCertificationType(
                    certType,
                    ResolveRequirementLevel(certType, requiredCodes, recommendedCodes),
                    latestUploadedByCode))
                .OrderBy(certType => RequirementSort(certType.RequirementLevel))
                .ThenBy(certType => certType.DisplayOrder)
                .ThenBy(certType => certType.Name)
                .ToList();
        }

        private static CertificationTypeResponseDto MapCertificationType(
            CertificationTypeEntity certType,
            OccupationRequirementLevel requirementLevel,
            Dictionary<string, WorkerCertificationEntity> latestUploadedByCode)
        {
            latestUploadedByCode.TryGetValue(certType.Code, out var upload);
            var isUploaded = upload is not null && UploadedCertificationStatuses.Contains(upload.Status);

            return new CertificationTypeResponseDto
            {
                Id = certType.Id,
                Code = certType.Code,
                Name = certType.Name,
                Description = certType.Description,
                OccupationCategoryId = certType.OccupationCategoryId,
                OccupationId = certType.OccupationId,
                IsMandatory = requirementLevel == OccupationRequirementLevel.Required,
                IsRecommended = requirementLevel == OccupationRequirementLevel.Recommended,
                RequiresExpiryDate = certType.RequiresExpiryDate,
                RequiresCertificateNumber = certType.RequiresCertificateNumber,
                AcceptedFileTypes = certType.AcceptedFileTypes,
                TrustWeightPercent = certType.TrustWeightPercent,
                DisplayOrder = certType.DisplayOrder,
                RequirementLevel = requirementLevel.ToString(),
                IsUploaded = isUploaded,
                UploadedCertificationId = upload?.Id,
                UploadedStatus = upload?.Status.ToString(),
                UploadedAt = upload?.UploadedAt,
            };
        }

        private static OccupationRequirementLevel ResolveRequirementLevel(
            CertificationTypeEntity certType,
            HashSet<string> requiredCodes,
            HashSet<string> recommendedCodes)
        {
            if (certType.IsMandatory || requiredCodes.Contains(certType.Code))
            {
                return OccupationRequirementLevel.Required;
            }

            if (certType.IsRecommended || recommendedCodes.Contains(certType.Code))
            {
                return OccupationRequirementLevel.Recommended;
            }

            return OccupationRequirementLevel.Optional;
        }

        private static int RequirementSort(string requirementLevel) => requirementLevel switch
        {
            nameof(OccupationRequirementLevel.Required) => 0,
            nameof(OccupationRequirementLevel.Recommended) => 1,
            _ => 2,
        };

        private static HashSet<string> GetMappedCertificationCodes(IEnumerable<OccupationVerificationRequirementEntity> requirements)
        {
            var codes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var requirement in requirements)
            {
                var requirementText = $"{requirement.RequirementCode} {requirement.RequirementName} {requirement.RequirementType}";

                if (ContainsAll(requirementText, "food", "safety"))
                {
                    codes.Add("food-safety-cert");
                }

                if (ContainsAll(requirementText, "first", "aid"))
                {
                    codes.Add("first-aid-cert");
                }

                if (ContainsAny(requirementText, "pdp", "professional driving permit"))
                {
                    codes.Add("pdp");
                }
            }

            return codes;
        }

        private static HashSet<string> GetCapabilityCertificationCodes(List<WorkerCapabilityProfileEntity> capabilityProfiles)
        {
            var codes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var profile in capabilityProfiles)
            {
                if (string.IsNullOrWhiteSpace(profile.OccupationSpecificData))
                {
                    continue;
                }

                using var document = JsonDocument.Parse(profile.OccupationSpecificData);
                var data = document.RootElement;
                var selectedLicenseCode = GetLicenseCode(GetString(data, "licenseType"));

                if (selectedLicenseCode is not null)
                {
                    codes.Add($"drivers-license-code-{selectedLicenseCode}");
                }

                if (GetBoolean(data, "pdpValid") == true)
                {
                    codes.Add("pdp");
                }

                if (HasCapabilityValue(data, "foodSafetyCertified", "foodStorage", "foodPrep", "foodHandling", "foodPortioning"))
                {
                    codes.Add("food-safety-cert");
                    codes.Add("food-handling-cert");
                }

                if (HasCapabilityValue(data, "firstAidTrained", "safetyTraining", "safetyCompliance"))
                {
                    codes.Add("first-aid-cert");
                }

                if (HasCapabilityValue(data, "forkliftLicenseValid", "forkliftType"))
                {
                    codes.Add("forklift-cert");
                }

                if (HasCapabilityValue(data, "responsibleAlcohol"))
                {
                    codes.Add("responsible-alcohol-service-cert");
                }

                if (HasCapabilityValue(data, "licenseCompliance"))
                {
                    codes.Add("liquor-law-cert");
                    codes.Add("liquor-law-cert-supervisor");
                }

                if (HasCapabilityValue(data, "haccpKnowledge"))
                {
                    codes.Add("haccp-training-cert");
                }

                if (HasCapabilityValue(data, "allergenAwareness", "dietaryRequirements"))
                {
                    codes.Add("food-allergen-training");
                }

                if (HasCapabilityValue(data, "eventSetupTeardown", "outdoorCatering", "corporateEvents", "weddingEvents"))
                {
                    codes.Add("event-catering-cert");
                }

                if (HasCapabilityValue(data, "teamSizeManaged", "shiftManagement", "teamLeadership", "staffTraining"))
                {
                    codes.Add("restaurant-supervisor-cert");
                    codes.Add("hospitality-management-cert");
                }

                if (HasCapabilityValue(data, "hairColoring", "balayage", "hairTreatments"))
                {
                    codes.Add("hair-coloring-chemical-cert");
                }

                if (HasCapabilityValue(data, "skinFade", "fadeCuts", "razorWork"))
                {
                    codes.Add("advanced-fade-techniques");
                }

                if (HasCapabilityValue(data, "bridalMakeup"))
                {
                    codes.Add("bridal-makeup-certification");
                }

                if (HasCapabilityValue(data, "airbrushing"))
                {
                    codes.Add("airbrush-makeup-training");
                }
            }

            return codes;
        }

        private static bool HasCapabilityValue(JsonElement data, params string[] keys)
        {
            return keys.Any(key => TryGetProperty(data, key, out var value) && IsTruthyCapability(value));
        }

        private static bool IsTruthyCapability(JsonElement value)
        {
            return value.ValueKind switch
            {
                JsonValueKind.True => true,
                JsonValueKind.False or JsonValueKind.Null or JsonValueKind.Undefined => false,
                JsonValueKind.Array => value.GetArrayLength() > 0,
                JsonValueKind.Number => value.TryGetDecimal(out var number) && number > 0,
                JsonValueKind.String => !string.IsNullOrWhiteSpace(value.GetString()),
                _ => false,
            };
        }

        private static bool? GetBoolean(JsonElement data, string key)
        {
            return TryGetProperty(data, key, out var value) && value.ValueKind is JsonValueKind.True or JsonValueKind.False
                ? value.GetBoolean()
                : null;
        }

        private static string? GetString(JsonElement data, string key)
        {
            return TryGetProperty(data, key, out var value) && value.ValueKind == JsonValueKind.String
                ? value.GetString()
                : null;
        }

        private static bool TryGetProperty(JsonElement data, string key, out JsonElement value)
        {
            if (data.TryGetProperty(key, out value))
            {
                return true;
            }

            var pascalKey = char.ToUpperInvariant(key[0]) + key[1..];
            return data.TryGetProperty(pascalKey, out value);
        }

        private static string? GetLicenseCode(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            if (value.Contains("code 8", StringComparison.OrdinalIgnoreCase))
            {
                return "8";
            }

            if (value.Contains("code 10", StringComparison.OrdinalIgnoreCase))
            {
                return "10";
            }

            return value.Contains("code 14", StringComparison.OrdinalIgnoreCase) ? "14" : null;
        }

        private static bool ContainsAll(string value, params string[] terms)
        {
            return terms.All(term => value.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        private static bool ContainsAny(string value, params string[] terms)
        {
            return terms.Any(term => value.Contains(term, StringComparison.OrdinalIgnoreCase));
        }
    }
}
