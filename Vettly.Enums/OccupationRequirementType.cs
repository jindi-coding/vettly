// <copyright file="OccupationRequirementType.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// Identifies the specific type of requirement that must be met for an occupation.
    /// </summary>
    public enum OccupationRequirementType
    {
        /// <summary>National identity document verification.</summary>
        Identity,

        /// <summary>Criminal record check.</summary>
        CriminalCheck,

        /// <summary>Credit and financial risk check.</summary>
        CreditCheck,

        /// <summary>Valid driver's licence.</summary>
        DriverLicense,

        /// <summary>Professional Driving Permit (PDP).</summary>
        PDP,

        /// <summary>Official driving record from the licensing authority.</summary>
        DrivingRecord,

        /// <summary>Registered trade certificate (e.g., electrician, plumber).</summary>
        TradeCertificate,

        /// <summary>Valid forklift operator certificate.</summary>
        ForkliftCertificate,

        /// <summary>Food safety handling certificate.</summary>
        FoodSafetyCertificate,

        /// <summary>Valid first-aid certificate.</summary>
        FirstAidCertificate,

        /// <summary>Employment or character reference.</summary>
        Reference,

        /// <summary>Completed capability profile for the occupation.</summary>
        CapabilityProfile,

        /// <summary>Demonstrated prior work experience in the occupation.</summary>
        WorkExperience,

        /// <summary>Confirmation that the worker has the required tools or equipment.</summary>
        ToolAvailability,

        /// <summary>Availability for emergency or after-hours call-outs.</summary>
        EmergencyAvailability,
    }
}
