// <copyright file="RatingDirection.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// Indicates who is rating whom within a hire engagement.
    /// </summary>
    public enum RatingDirection
    {
        /// <summary>The employer is rating the worker's performance.</summary>
        EmployerToWorker = 1,

        /// <summary>The worker is rating the employer's conduct.</summary>
        WorkerToEmployer = 2,
    }
}
