// <copyright file="VerificationSubjectType.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// Describes the business subject being verified.
    /// </summary>
    public enum VerificationSubjectType
    {
        /// <summary>Worker profile verification.</summary>
        Worker = 0,

        /// <summary>Individual employer verification.</summary>
        EmployerIndividual = 1,

        /// <summary>Company employer verification.</summary>
        EmployerCompany = 2,

        /// <summary>Company employer director or authorised representative verification.</summary>
        EmployerCompanyDirector = 4,

        /// <summary>Employer-owned vehicle verification.</summary>
        Vehicle = 3,
    }
}
