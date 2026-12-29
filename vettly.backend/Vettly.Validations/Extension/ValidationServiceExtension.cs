// <copyright file="ValidationServiceExtension.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Extension
{
    using FluentValidation;
    using Microsoft.Extensions.DependencyInjection;

    public static class ValidationServiceExtension
    {
        public static IServiceCollection AddCustomValidation(this IServiceCollection services)
        {
            services.AddValidatorsFromAssembly(typeof(ValidationServiceExtension).Assembly);
            return services;
        }
    }
}
