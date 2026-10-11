// <copyright file="DatabaseServiceExtension.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Web.ServiceExtensions
{
    using Microsoft.AspNetCore.Identity;
    using Microsoft.EntityFrameworkCore;
    using Vettly.Data.Context;
    using Vettly.Entities.Account;

    /// <summary>
    /// Extension methods for registering the EF Core database context and ASP.NET Core Identity.
    /// </summary>
    internal static class DatabaseServiceExtension
    {
        /// <summary>
        /// Registers the <see cref="VettlyContext"/> and configures ASP.NET Core Identity with lockout policies.
        /// </summary>
        /// <param name="services">The service collection to register services into.</param>
        /// <param name="configuration">The application configuration used to resolve the connection string.</param>
        public static void AddDatabaseExtension(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<VettlyContext>(options => options.UseSqlServer(configuration.GetConnectionString("DefaultConnection") ??
                configuration["Values:ConnectionStrings:DefaultConnection"]));

            services
                .AddIdentity<ApplicationUserEntity, IdentityRole>(options =>
                {
                    options.User.RequireUniqueEmail = true;
                    options.SignIn.RequireConfirmedEmail = false;
                    options.Password.RequiredLength = 8;
                    options.Password.RequireDigit = true;
                    options.Password.RequireLowercase = true;
                    options.Password.RequireUppercase = true;
                    options.Password.RequireNonAlphanumeric = false;
                    options.Lockout.AllowedForNewUsers = true;
                    options.Lockout.MaxFailedAccessAttempts = 5;
                    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                })
                .AddEntityFrameworkStores<VettlyContext>()
                .AddDefaultTokenProviders();
        }
    }
}
