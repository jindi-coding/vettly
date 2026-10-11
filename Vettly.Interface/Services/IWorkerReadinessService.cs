// <copyright file="IWorkerReadinessService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    /// <summary>
    /// Evaluates whether a worker has satisfied all mandatory occupation requirements.
    /// </summary>
    public interface IWorkerReadinessService
    {
        /// <summary>
        /// Evaluates all occupation-based mandatory requirements for the given worker profile.
        /// </summary>
        /// <param name="workerProfileId">The worker profile identifier to evaluate.</param>
        /// <returns>A readiness result indicating completeness score and any missing requirements.</returns>
        Task<WorkerReadinessResult> EvaluateAsync(int workerProfileId);
    }

    /// <summary>
    /// Result of a worker readiness evaluation against mandatory occupation requirements.
    /// </summary>
    public class WorkerReadinessResult
    {
        /// <summary>Whether the worker has met all mandatory requirements and may submit for verification.</summary>
        public bool CanSubmitForVerification { get; set; }

        /// <summary>Human-readable names of mandatory requirements the worker has not yet fulfilled.</summary>
        public List<string> MissingMandatoryRequirements { get; set; } = [];

        /// <summary>Human-readable names of recommended requirements the worker has not yet fulfilled.</summary>
        public List<string> MissingRecommendedRequirements { get; set; } = [];

        /// <summary>Profile completeness score from 0 to 100.</summary>
        public int CompletenessScore { get; set; }
    }
}
