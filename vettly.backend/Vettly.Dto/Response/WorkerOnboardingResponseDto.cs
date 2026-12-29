// <copyright file="WorkerOnboardingResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    using Vettly.Enums;

    /// <summary>
    /// Response returned after each worker onboarding operation.
    /// </summary>
    public class WorkerOnboardingResponseDto
    {
        public required int ProfileId { get; set; }

        public required string UserId { get; set; }

        public required string FirstName { get; set; }

        public required string LastName { get; set; }

        public required WorkerStatus WorkerStatus { get; set; }

        public required int CompletenessPercentage { get; set; }

        public required bool HasCoreProfile { get; set; }

        public required bool HasOccupation { get; set; }

        public required bool HasAddress { get; set; }

        public required bool HasRequiredInformation { get; set; }
    }
}
