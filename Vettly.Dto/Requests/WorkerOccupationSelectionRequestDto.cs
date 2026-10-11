// <copyright file="WorkerOccupationSelectionRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    /// <summary>
    /// Request used to replace the worker's selected occupations during onboarding.
    /// </summary>
    public class WorkerOccupationSelectionRequestDto
    {
        public required IReadOnlyCollection<int> OccupationIds { get; set; }
    }
}
