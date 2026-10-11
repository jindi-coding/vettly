// <copyright file="CorsServiceExtension.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Web.ServiceExtensions
{
    using Vettly.Dto.Configuration;

    /// <summary>
    /// Extension methods for registering CORS policy configuration.
    /// </summary>
    public static class CorsServiceExtension
    {
        /// <summary>The named CORS policy applied globally by the middleware pipeline.</summary>
        public const string PolicyName = "VettlyCorsPolicy";

        /// <summary>
        /// Reads CORS settings from configuration and registers the named CORS policy.
        /// </summary>
        /// <param name="services">The service collection to register services into.</param>
        /// <param name="configuration">The application configuration used to read CORS settings.</param>
        public static void AddCorsConfig(this IServiceCollection services, IConfiguration configuration)
        {
            var corsSettings = configuration.GetSection("Values:Cors").Get<Cors>() ?? new Cors();

            services.AddCors(options =>
            {
                options.AddPolicy(PolicyName, builder =>
                {
                    if (corsSettings.AllowedOrigins.Length > 0)
                    {
                        builder.WithOrigins(corsSettings.AllowedOrigins);
                    }

                    builder
                        .AllowAnyMethod()
                        .AllowAnyHeader();

                    if (corsSettings.AllowCredentials)
                    {
                        builder.AllowCredentials();
                    }
                });
            });
        }
    }
}
