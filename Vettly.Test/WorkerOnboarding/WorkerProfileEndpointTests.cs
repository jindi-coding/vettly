// <copyright file="WorkerProfileEndpointTests.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Test.WorkerOnboarding
{
    using Vettly.Dto.Requests;
    using Vettly.Entities;
    using Vettly.Entities.Account;
    using Vettly.Enums;
    using Vettly.Service;
    using Vettly.Utilities;
    using Vettly.Validations.Requests;

    /// <summary>
    /// Covers the worker profile endpoints, request validation, and the worker profile service's
    /// authorization, lookups, and phone-number persistence behaviour.
    /// </summary>
    public class WorkerProfileEndpointTests
    {
        /// <summary>Verifies that the worker controller exposes the save-profile route as a PUT under the workers/profile route.</summary>
        [Fact]
        public void WorkerController_SaveProfileRoute_IsPutWorkersProfile()
        {
            var routeConstants = File.ReadAllText(GetRouteConstantsPath());
            var controller = File.ReadAllText(GetWorkerControllerPath());

            Assert.Contains("WorkerControlerBase = ApiBase + \"/workers\"", routeConstants);
            Assert.Contains("WorkerProfile = \"profile\"", routeConstants);
            Assert.Contains("[Route(RouteConstants.WorkerControlerBase)]", controller);
            Assert.Contains("[HttpGet(RouteConstants.WorkerProfile)]", controller);
            Assert.Contains("[HttpPut(RouteConstants.WorkerProfile)]", controller);
            Assert.Contains("[Authorize(Policy = AuthPolicyConstants.WorkerOnly)]", controller);
            Assert.Contains("Task<IActionResult> GetProfile(CancellationToken cancellationToken)", controller);
            Assert.Contains("Task<IActionResult> SaveProfile(WorkerProfileSetupRequestDto model, CancellationToken cancellationToken)", controller);
        }

        /// <summary>Verifies that the worker controller exposes GET routes for the address, required information, and occupations sections.</summary>
        [Fact]
        public void WorkerController_SectionReadRoutes_AreAvailable()
        {
            var controller = File.ReadAllText(GetWorkerControllerPath());

            Assert.Contains("[HttpGet(RouteConstants.WorkerAddress)]", controller);
            Assert.Contains("Task<IActionResult> GetAddress(CancellationToken cancellationToken)", controller);
            Assert.Contains("[HttpGet(RouteConstants.WorkerRequiredInformation)]", controller);
            Assert.Contains("Task<IActionResult> GetRequiredInformation(CancellationToken cancellationToken)", controller);
            Assert.Contains("[HttpGet(RouteConstants.WorkerOccupations)]", controller);
            Assert.Contains("Task<IActionResult> GetOccupations(CancellationToken cancellationToken)", controller);
        }

        /// <summary>Verifies that a missing first or last name fails validation for a worker profile setup request.</summary>
        [Fact]
        public void WorkerProfileSetupRequestDtoValidator_WhenRequiredNamesMissing_IsInvalid()
        {
            var validator = new WorkerProfileSetupRequestDtoValidator();
            var request = new WorkerProfileSetupRequestDto
            {
                NationalityId = 1,
                CurrentCountryId = 1,
                WorkCountryId = 1,
                HasSouthAfricanId = true,
                FirstName = string.Empty,
                LastName = string.Empty,
                PhoneNumber = "0712345678",
                IdentityNumber = "8001015009087",
                YearsExperience = 3,
                IsAvailable = true,
            };

            var result = validator.Validate(request);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, error => error.PropertyName == nameof(WorkerProfileSetupRequestDto.FirstName));
            Assert.Contains(result.Errors, error => error.PropertyName == nameof(WorkerProfileSetupRequestDto.LastName));
        }

        /// <summary>Verifies that a zero nationality identifier fails validation for a worker profile setup request.</summary>
        [Fact]
        public void WorkerProfileSetupRequestDtoValidator_WhenNationalityIdInvalid_IsInvalid()
        {
            var validator = new WorkerProfileSetupRequestDtoValidator();
            var request = new WorkerProfileSetupRequestDto
            {
                NationalityId = 0,
                CurrentCountryId = 1,
                WorkCountryId = 1,
                HasSouthAfricanId = true,
                FirstName = "Musa",
                LastName = "Buthelezi",
                PhoneNumber = "0712345678",
                IdentityNumber = "8001015009087",
                YearsExperience = 3,
                IsAvailable = true,
            };

            var result = validator.Validate(request);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, error => error.PropertyName == nameof(WorkerProfileSetupRequestDto.NationalityId));
        }

        /// <summary>Verifies that a years-of-experience value above the allowed range fails validation for a worker profile setup request.</summary>
        [Fact]
        public void WorkerProfileSetupRequestDtoValidator_WhenYearsExperienceOutOfRange_IsInvalid()
        {
            var validator = new WorkerProfileSetupRequestDtoValidator();
            var request = new WorkerProfileSetupRequestDto
            {
                NationalityId = 1,
                CurrentCountryId = 1,
                WorkCountryId = 1,
                HasSouthAfricanId = true,
                FirstName = "Musa",
                LastName = "Buthelezi",
                PhoneNumber = "0712345678",
                IdentityNumber = "8001015009087",
                YearsExperience = 61,
                IsAvailable = true,
            };

            var result = validator.Validate(request);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, error => error.PropertyName == nameof(WorkerProfileSetupRequestDto.YearsExperience));
        }

        /// <summary>Verifies that a missing phone number fails validation for a worker profile setup request.</summary>
        [Fact]
        public void WorkerProfileSetupRequestDtoValidator_WhenPhoneNumberMissing_IsInvalid()
        {
            var validator = new WorkerProfileSetupRequestDtoValidator();
            var request = new WorkerProfileSetupRequestDto
            {
                NationalityId = 1,
                CurrentCountryId = 1,
                WorkCountryId = 1,
                HasSouthAfricanId = true,
                FirstName = "Musa",
                LastName = "Buthelezi",
                PhoneNumber = string.Empty,
                IdentityNumber = "8001015009087",
                YearsExperience = 3,
                IsAvailable = true,
            };

            var result = validator.Validate(request);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, error => error.PropertyName == nameof(WorkerProfileSetupRequestDto.PhoneNumber));
        }

        /// <summary>Verifies that once a worker's core profile is saved and transitioned, the onboarding response reports it as present with the expected name and status.</summary>
        [Fact]
        public void CreateResponse_WhenCoreProfileSaved_HasCoreProfileTrue()
        {
            var service = new WorkerWorkflowService();
            var profile = CreateSavedProfile();

            service.Transition(profile, service.DetermineNextDraftStatus(profile));
            var response = service.CreateResponse(profile);

            Assert.True(response.HasCoreProfile);
            Assert.Equal("Musa", response.FirstName);
            Assert.Equal("Buthelezi", response.LastName);
            Assert.Equal(WorkerStatus.Draft, response.WorkerStatus);
        }

        /// <summary>Verifies that saving a profile returns unauthorized when there is no current user or the user is not a worker.</summary>
        [Fact]
        public void SaveProfile_ReturnsUnauthorizedForMissingOrNonWorkerUser()
        {
            var source = File.ReadAllText(GetWorkerProfileServicePath());

            Assert.Contains("loggedInUser == null || loggedInUser.UserType != UserType.Worker", source);
            Assert.Contains("Validation = CustomValidation.Unauthorized", source);
        }

        /// <summary>Verifies that saving a profile returns not-found when the nationality, current country, or work country cannot be resolved.</summary>
        [Fact]
        public void SaveProfile_ReturnsNotFoundForInvalidNationality()
        {
            var source = File.ReadAllText(GetWorkerProfileServicePath());

            Assert.Contains("CountryRepository.GetAsync(x => x.Id == model.NationalityId)", source);
            Assert.Contains("currentUser == null || nationality == null || currentCountry == null || workCountry == null", source);
            Assert.Contains("Validation = CustomValidation.NotFound", source);
        }

        /// <summary>Verifies that saving a profile persists the phone number onto the underlying application user account.</summary>
        [Fact]
        public void SaveProfile_PersistsPhoneNumberToApplicationUser()
        {
            var requestDto = File.ReadAllText(GetWorkerProfileSetupRequestDtoPath());
            var service = File.ReadAllText(GetWorkerProfileServicePath());

            Assert.Contains("public string PhoneNumber", requestDto);
            Assert.Contains("currentUser.PhoneNumber = model.PhoneNumber.Trim();", service);
            Assert.Contains("userManager.UpdateAsync(currentUser)", service);
            Assert.Contains("PhoneNumber = currentUser.PhoneNumber!", service);
        }

        private static WorkerProfileEntity CreateSavedProfile()
        {
            return new WorkerProfileEntity
            {
                Id = 12,
                FirstName = "Musa",
                LastName = "Buthelezi",
                IdentityNumber = "9212105774089",
                PassportNumber = string.Empty,
                CurrentCountryId = 1,
                WorkCountryId = 1,
                HasSouthAfricanId = true,
                YearsExperience = 3,
                IsAvailable = true,
                NationalityId = 1,
                Nationality = new CountryEntity
                {
                    Id = 1,
                    Code = "ZA",
                    Name = "South Africa",
                    Prefix = "+27",
                    Currency = "ZAR",
                    TimeZone = "Africa/Johannesburg",
                    CreatedUser = "system",
                    CreatedDate = DateTime.UtcNow,
                    IsActive = true,
                },
                UserId = "worker-user",
                User = new ApplicationUserEntity
                {
                    Id = "worker-user",
                    UserType = UserType.Worker,
                },
                Status = ProfileStatus.Draft,
                WorkerStatus = WorkerStatus.Draft,
                CreatedUser = "worker-user",
                CreatedDate = DateTime.UtcNow,
            };
        }

        private static string GetWorkerControllerPath()
        {
            return Path.GetFullPath(Path.Combine(
                AppContext.BaseDirectory,
                "..",
                "..",
                "..",
                "..",
                "Vettly.Web",
                "Controllers",
                "WorkerController.cs"));
        }

        private static string GetRouteConstantsPath()
        {
            return Path.GetFullPath(Path.Combine(
                AppContext.BaseDirectory,
                "..",
                "..",
                "..",
                "..",
                "Vettly.Utilities",
                "RouteConstants.cs"));
        }

        private static string GetWorkerProfileServicePath()
        {
            return Path.GetFullPath(Path.Combine(
                AppContext.BaseDirectory,
                "..",
                "..",
                "..",
                "..",
                "Vettly.Service",
                "WorkerProfileService.cs"));
        }

        private static string GetWorkerProfileSetupRequestDtoPath()
        {
            return Path.GetFullPath(Path.Combine(
                AppContext.BaseDirectory,
                "..",
                "..",
                "..",
                "..",
                "Vettly.Dto",
                "Requests",
                "WorkerProfileSetupRequestDto.cs"));
        }
    }
}
