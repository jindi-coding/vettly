// <copyright file="VerificationType.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// Categorises the type of verification check performed on a worker.
    /// </summary>
    public enum VerificationType
    {
        /// <summary>National identity document check.</summary>
        Identity,

        /// <summary>Driver's licence validation.</summary>
        License,

        /// <summary>Criminal background screening.</summary>
        BackgroundCheck,

        /// <summary>Employment or personal reference check.</summary>
        Reference,

        /// <summary>Academic or trade qualification verification.</summary>
        Qualification,

        /// <summary>Selfie or liveness verification.</summary>
        Selfie,

        /// <summary>Anti-money-laundering screening.</summary>
        AML,

        /// <summary>Criminal clearance or criminal background certificate check.</summary>
        CriminalClearance,

        /// <summary>Vehicle registration document verification.</summary>
        VehicleRegistration,

        /// <summary>Vehicle licence disk verification.</summary>
        VehicleLicenseDisk,

        /// <summary>Vehicle photo review.</summary>
        VehiclePhotos,

        /// <summary>Company registration document verification.</summary>
        CompanyRegistration,

        /// <summary>Professional certification or trade document verification.</summary>
        ProfessionalCertification,

        /// <summary>Driver licence verification.</summary>
        DriverLicense,

        /// <summary>Professional driving permit verification.</summary>
        ProfessionalDrivingPermit,

        /// <summary>Driving record verification.</summary>
        DrivingRecord,

        /// <summary>Credit bureau or payment risk check.</summary>
        CreditCheck,

        /// <summary>Registered business or company verification.</summary>
        Business,

        /// <summary>Vehicle lookup or ownership verification.</summary>
        Vehicle,

        /// <summary>Bank account ownership or validity verification.</summary>
        BankAccount,

        /// <summary>Anti-money-laundering and PEP screening.</summary>
        AmlPep,
    }
}
