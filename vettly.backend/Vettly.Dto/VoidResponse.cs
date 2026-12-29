// <copyright file="VoidResponse.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto;

using Vettly.Utilities;

public class VoidResponse
{
    public ValidationMessage Validation { get; set; } = new();
}
