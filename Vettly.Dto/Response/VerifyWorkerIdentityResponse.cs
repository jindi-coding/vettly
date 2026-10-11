// <copyright file="VerifyWorkerIdentityResponse.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    public sealed class VerifyWorkerIdentityResponse
    {
        public int VerificationRequestId { get; set; }

        public string Status { get; set; } = string.Empty;

        public string? Message { get; set; }

        public string? SaIdStatus { get; set; }

        public string? AliveDeathStatus { get; set; }

        /// <summary>The Home Affairs alive/deceased fact ("Alive", "Deceased", or "Unknown"), independent of <see cref="AliveDeathStatus"/>.</summary>
        public string? LifeStatus { get; set; }

        /// <summary>The recorded date of death, when <see cref="LifeStatus"/> is "Deceased".</summary>
        public DateTime? DeceasedDate { get; set; }

        public string? FaceMatchStatus { get; set; }

        public bool UsedCachedSaIdResult { get; set; }

        public bool UsedCachedAliveDeathResult { get; set; }

        public bool UsedCachedFaceMatchResult { get; set; }
    }
}
