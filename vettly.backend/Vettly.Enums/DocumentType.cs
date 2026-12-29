// <copyright file="DocumentType.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// Classifies the type of document uploaded by a worker during onboarding or verification.
    /// </summary>
    public enum DocumentType
    {
        /// <summary>National identity document (ID book or smart card).</summary>
        Identity,

        /// <summary>Passport document.</summary>
        Passport,

        /// <summary>Driver's licence document.</summary>
        DriverLicense,

        /// <summary>Police clearance certificate.</summary>
        PoliceClearance,

        /// <summary>Proof of residential address.</summary>
        ProofOfAddress,

        /// <summary>Academic or trade qualification certificate.</summary>
        Qualification,

        /// <summary>Vehicle registration certificate.</summary>
        VehicleRegistration,

        /// <summary>Operating licence for transport or trade activities.</summary>
        OperatingLicense,
    }
}
