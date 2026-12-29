// <copyright file="VehicleDocumentType.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// Classifies the type of document uploaded for a vehicle.
    /// </summary>
    public enum VehicleDocumentType
    {
        /// <summary>Vehicle insurance certificate.</summary>
        Insurance = 0,

        /// <summary>Annual licence disk confirming the vehicle is licenced to operate on public roads.</summary>
        LicenseDisk = 1,

        /// <summary>Roadworthy certificate confirming the vehicle is mechanically safe.</summary>
        Roadworthy = 2,

        /// <summary>Photographs of the vehicle exterior and interior.</summary>
        VehiclePhotos = 3,

        /// <summary>Document proving ownership of the vehicle (e.g., title deed or registration papers).</summary>
        OwnershipDocument = 4,
    }
}
