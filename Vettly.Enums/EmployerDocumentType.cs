// <copyright file="EmployerDocumentType.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// Classifies the type of document uploaded by an employer to verify their business.
    /// </summary>
    public enum EmployerDocumentType
    {
        /// <summary>Company registration certificate from the relevant authority (e.g., CIPC).</summary>
        CompanyRegistration = 0,

        /// <summary>Proof of the company's registered or operating address.</summary>
        ProofOfAddress = 1,

        /// <summary>Tax clearance certificate issued by the revenue authority.</summary>
        TaxClearance = 2,

        /// <summary>Identity document of a director or authorised signatory.</summary>
        DirectorIdentity = 3,
    }
}
