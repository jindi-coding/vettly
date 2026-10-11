// <copyright file="Index.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Web.ServiceExtensions
{
    using System.Text;
    using Hangfire;
    using Microsoft.AspNetCore.Authentication.JwtBearer;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc.Controllers;
    using Microsoft.IdentityModel.Tokens;
    using Microsoft.OpenApi;
    using Swashbuckle.AspNetCore.SwaggerGen;
    using Vettly.Dto.Configuration;
    using Vettly.Enums;
    using Vettly.Interface.Services.Verification;
    using Vettly.Mapping.Extensions;
    using Vettly.Repository.Extensions;
    using Vettly.Service.Extensions;
    using Vettly.Utilities;
    using Vettly.Validations.Extension;

    /// <summary>
    /// Provides extension methods to register application and infrastructure services into an IServiceCollection.
    /// </summary>
    internal static class Index
    {
        /// <summary>
        /// Registers all application services, authentication, authorisation, CORS, repositories, mapping, and Swagger.
        /// </summary>
        /// <param name="services">The service collection to register services into.</param>
        /// <param name="configuration">The application configuration.</param>
        public static void AddIndex(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHttpContextAccessor();
            services.AddHttpClient();
            services.AddOptions();
            services.Configure<AppSettings>(configuration.GetSection("Values"));

            services.AddDatabaseExtension(configuration);
            services.AddJwtAuthentication(configuration);
            services.AddAuthorization(options =>
            {
                options.AddPolicy(AuthPolicyConstants.WorkerOnly, policy =>
                    policy.RequireAuthenticatedUser().RequireRole(UserType.Worker.ToString()));

                options.AddPolicy(AuthPolicyConstants.EmployerOnly, policy =>
                    policy.RequireAuthenticatedUser().RequireRole(UserType.Employer.ToString(), UserType.ServiceProvider.ToString()));

                options.AddPolicy(AuthPolicyConstants.ServiceProviderOnly, policy =>
                    policy.RequireAuthenticatedUser().RequireRole(UserType.ServiceProvider.ToString()));

                options.AddPolicy(AuthPolicyConstants.EmployerAccountOnly, policy =>
                    policy.RequireAuthenticatedUser()
                        .RequireRole(UserType.Employer.ToString())
                        .RequireClaim("accountStatus", AccountLifecycleStatus.Active.ToString(), AccountLifecycleStatus.Pending.ToString()));

                options.AddPolicy(AuthPolicyConstants.AdminOnly, policy =>
                    policy.RequireAuthenticatedUser().RequireRole(UserType.Admin.ToString()));

                options.AddPolicy(AuthPolicyConstants.ActiveAccountOnly, policy =>
                    policy.RequireAuthenticatedUser().RequireClaim("accountStatus", AccountLifecycleStatus.Active.ToString(), AccountLifecycleStatus.Pending.ToString()));
            });
            services.AddCorsConfig(configuration);

            services.AddCustomRepositories();
            services.AddCustomServices(configuration);
            services.AddHangfireRetryInfrastructure(configuration);
            services.AddRepositoryEntitiesServiceExtension(configuration);
            services.AddCustomMappings();
            services.AddCustomValidation();
            services.AddEndpointsApiExplorer();
            services.AddSwaggerDocumentation();
        }

        private static void AddHangfireRetryInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration["Values:ConnectionStrings:DefaultConnection"];

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                return;
            }

            services.AddHangfire(config => config
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UseSqlServerStorage(connectionString));
            services.AddHangfireServer();
            services.AddScoped<IVerificationRetryScheduler, HangfireVerificationRetryScheduler>();
        }

        /// <summary>
        /// Registers Swagger/OpenAPI documentation with JWT bearer security definition and authorization operation filter.
        /// </summary>
        /// <param name="services">The service collection to register services into.</param>
        private static void AddSwaggerDocumentation(this IServiceCollection services)
        {
            services.AddSwaggerGen(options =>
            {
                options.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Description = "Enter the JWT access token only. Swagger UI will add the Bearer prefix.",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                });

                options.OperationFilter<AuthorizeOperationFilter>();
            });
        }

        /// <summary>
        /// Configures JWT bearer authentication using settings from the <c>Values:JWT</c> configuration section.
        /// Throws if the secret is missing or shorter than 32 bytes.
        /// </summary>
        /// <param name="services">The service collection to register services into.</param>
        /// <param name="configuration">The application configuration.</param>
        private static void AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            var jwtSettings = configuration.GetSection("Values:JWT").Get<JWT>() ?? new JWT();

            if (string.IsNullOrWhiteSpace(jwtSettings.Secret))
            {
                throw new InvalidOperationException("JWT secret is not configured. Set Values:JWT:Secret through user-secrets, environment variables, or a secure secret store.");
            }

            var signingKey = Encoding.UTF8.GetBytes(jwtSettings.Secret);
            if (signingKey.Length < 32)
            {
                throw new InvalidOperationException("JWT secret must be at least 256 bits (32 bytes).");
            }

            services
                .AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(options =>
                {
                    options.RequireHttpsMetadata = true;
                    options.SaveToken = false;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = jwtSettings.Issuer,
                        ValidateAudience = true,
                        ValidAudience = jwtSettings.Audience,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(signingKey),
                        ValidateLifetime = true,
                        RequireExpirationTime = true,
                        RequireSignedTokens = true,
                        ClockSkew = TimeSpan.FromMinutes(2),
                    };

                    options.Events = new JwtBearerEvents
                    {
                        OnAuthenticationFailed = context =>
                        {
                            var logger = context.HttpContext.RequestServices
                                .GetRequiredService<ILoggerFactory>()
                                .CreateLogger("JwtBearer");

                            logger.LogWarning(
                                context.Exception,
                                "JWT authentication failed for {Method} {Path}.",
                                context.Request.Method,
                                context.Request.Path);

                            return Task.CompletedTask;
                        },
                        OnChallenge = context =>
                        {
                            var logger = context.HttpContext.RequestServices
                                .GetRequiredService<ILoggerFactory>()
                                .CreateLogger("JwtBearer");

                            logger.LogWarning(
                                "JWT challenge for {Method} {Path}. Authorization header present: {HasAuthorizationHeader}. Error: {Error}. Description: {ErrorDescription}.",
                                context.Request.Method,
                                context.Request.Path,
                                context.Request.Headers.ContainsKey("Authorization"),
                                context.Error,
                                context.ErrorDescription);

                            return Task.CompletedTask;
                        },
                    };
                });
        }

        /// <summary>
        /// Swagger operation filter that adds JWT bearer security requirements and 401/403 responses to
        /// endpoints that have <see cref="AuthorizeAttribute"/> and are not marked <see cref="AllowAnonymousAttribute"/>.
        /// </summary>
        private sealed class AuthorizeOperationFilter : IOperationFilter
        {
            /// <summary>
            /// Applies JWT security requirements and standard error responses to the Swagger operation.
            /// </summary>
            /// <param name="operation">The OpenAPI operation to modify.</param>
            /// <param name="context">Context containing action metadata.</param>
            public void Apply(OpenApiOperation operation, OperationFilterContext context)
            {
                var metadata = context.ApiDescription.ActionDescriptor.EndpointMetadata;
                var controllerActionDescriptor = context.ApiDescription.ActionDescriptor as ControllerActionDescriptor;

                var allowsAnonymous =
                    metadata.OfType<AllowAnonymousAttribute>().Any() ||
                    context.MethodInfo.GetCustomAttributes(true).OfType<AllowAnonymousAttribute>().Any() ||
                    controllerActionDescriptor?.MethodInfo.GetCustomAttributes(true).OfType<AllowAnonymousAttribute>().Any() == true;

                var requiresAuthorization =
                    metadata.OfType<AuthorizeAttribute>().Any() ||
                    context.MethodInfo.GetCustomAttributes(true).OfType<AuthorizeAttribute>().Any() ||
                    context.MethodInfo.DeclaringType?.GetCustomAttributes(true).OfType<AuthorizeAttribute>().Any() == true ||
                    controllerActionDescriptor?.MethodInfo.GetCustomAttributes(true).OfType<AuthorizeAttribute>().Any() == true ||
                    controllerActionDescriptor?.ControllerTypeInfo.GetCustomAttributes(true).OfType<AuthorizeAttribute>().Any() == true;

                if (allowsAnonymous || !requiresAuthorization)
                {
                    return;
                }

                operation.Security =
                [
                    new OpenApiSecurityRequirement
                    {
                        [
                            new OpenApiSecuritySchemeReference(
                                JwtBearerDefaults.AuthenticationScheme,
                                hostDocument: null)
                        ] = [],
                    }
                ];

                operation.Responses ??= new OpenApiResponses();
                operation.Responses.TryAdd("401", new OpenApiResponse { Description = "Unauthorized" });
                operation.Responses.TryAdd("403", new OpenApiResponse { Description = "Forbidden" });
            }
        }
    }
}
