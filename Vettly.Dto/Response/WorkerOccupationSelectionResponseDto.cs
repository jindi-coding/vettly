// <copyright file="WorkerOccupationSelectionResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Response containing the identifiers of the worker's currently selected occupations.
    /// </summary>
    public class WorkerOccupationSelectionResponseDto
    {
        /// <summary>Gets or sets the collection of occupation identifiers selected by the worker.</summary>
        public IReadOnlyCollection<int> OccupationIds { get; set; } = [];
    }
}
