// <copyright file="ResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto;

using Vettly.Utilities;

public class ResponseDto<T>
{
    public T? Data { get; set; }

    public ValidationMessage Validation { get; set; } = new ValidationMessage();
}
