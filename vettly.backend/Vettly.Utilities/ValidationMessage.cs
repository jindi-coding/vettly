// <copyright file="ValidationMessage.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Utilities
{
    using System.Collections.Generic;

    public class ValidationMessage
    {
        public int Code { get; set; }

        public List<string> Messages { get; set; } = [];
    }
}
