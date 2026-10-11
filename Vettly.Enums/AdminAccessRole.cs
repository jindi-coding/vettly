// <copyright file="AdminAccessRole.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// Defines the permission role assigned to an admin user.
    /// </summary>
    public enum AdminAccessRole
    {
        /// <summary>Full platform administration access.</summary>
        SuperAdmin = 1,

        /// <summary>Access limited to reviewing and approving worker verification documents.</summary>
        VerificationAdmin = 2,

        /// <summary>Access limited to managing payment and billing operations.</summary>
        PaymentAdmin = 3,

        /// <summary>Access limited to user support and basic account management.</summary>
        SupportAdmin = 4,
    }
}
