// <copyright file="VerificationCheckType.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// The type of automated provider check run against a worker as part of occupation verification.
    /// </summary>
    public enum VerificationCheckType
    {
        /// <summary>National identity document validation (ID book, smart card, passport).</summary>
        Identity = 1,

        /// <summary>Criminal record check via a registered bureau.</summary>
        CriminalCheck = 2,

        /// <summary>Credit and financial risk report.</summary>
        CreditCheck = 3,

        /// <summary>Vehicle registration and roadworthiness lookup.</summary>
        VehicleLookup = 4,

        /// <summary>Qualification or academic credential verification.</summary>
        QualificationCheck = 5,

        /// <summary>Anti-money laundering and politically exposed persons screening.</summary>
        AmlPepScreening = 6,

        /// <summary>Bank account validation and ownership confirmation.</summary>
        BankAccountVerification = 7,

        /// <summary>Biometric face match against a reference document.</summary>
        FaceMatch = 8,

        /// <summary>CIPC company registration check (relevant for self-employed workers).</summary>
        CipcCheck = 9,

        /// <summary>South African identity number verification.</summary>
        SAID = 10,

        /// <summary>CIPC company registration verification.</summary>
        CIPCCompany = 11,

        /// <summary>CIPC director lookup verification.</summary>
        CIPCDirector = 12,

        /// <summary>Driver licence verification.</summary>
        Licence = 13,

        /// <summary>Vehicle number plate lookup.</summary>
        NumberPlate = 14,

        /// <summary>Vehicle VIN decode lookup.</summary>
        VinDecode = 15,

        /// <summary>Document authenticity verification.</summary>
        DocumentVerification = 16,

        /// <summary>Enhanced alive/death status lookup for a South African identity number.</summary>
        AliveDeathStatus = 17,

        /// <summary>AML and PEP screening.</summary>
        AMLPEP = AmlPepScreening,

        SaIdVerification = SAID,

        EnhancedAliveDeathStatus = AliveDeathStatus,

        HomeAffairsIdPhoto = 18,

        IdDocumentOcr = DocumentVerification,

        PassportOcr = 19,

        DriversLicenseOcr = Licence,

        FaceMatchHomeAffairs = FaceMatch,

        FaceMatchStandard = 20,

        FaceMatchVerified = 21,

        PassiveLiveness = 22,

        CipcCompanyMatch = CIPCCompany,

        CipcDirectorSearch = CIPCDirector,

        ManualDocumentReview = 23,
    }
}
