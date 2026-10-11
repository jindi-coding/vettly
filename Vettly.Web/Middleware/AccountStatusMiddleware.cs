// <copyright file="AccountStatusMiddleware.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Web.Middleware
{
    using System.Security.Claims;
    using Microsoft.AspNetCore.Identity;
    using Vettly.Entities.Account;
    using Vettly.Enums;

    /// <summary>
    /// Middleware that inspects the authenticated user's account status and returns 403 Forbidden
    /// when the account is suspended or deleted, preventing further processing.
    /// </summary>
    internal sealed class AccountStatusMiddleware
    {
        private readonly RequestDelegate next;
        private readonly ILogger<AccountStatusMiddleware> logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="AccountStatusMiddleware"/> class.
        /// </summary>
        /// <param name="next">The next middleware in the pipeline.</param>
        /// <param name="logger">Logger for recording blocked requests.</param>
        public AccountStatusMiddleware(RequestDelegate next, ILogger<AccountStatusMiddleware> logger)
        {
            this.next = next;
            this.logger = logger;
        }

        /// <summary>
        /// Checks the authenticated user's account status and either blocks the request or delegates to the next middleware.
        /// </summary>
        /// <param name="context">The current HTTP context.</param>
        /// <param name="userManager">The Identity user manager used to load the account.</param>
        /// <returns>A task that completes when the request has been blocked or delegated.</returns>
        public async Task InvokeAsync(HttpContext context, UserManager<ApplicationUserEntity> userManager)
        {
            if (context.User.Identity?.IsAuthenticated == true)
            {
                var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (!string.IsNullOrWhiteSpace(userId))
                {
                    var user = await userManager.FindByIdAsync(userId);

                    if (user == null || user.AccountStatus is AccountLifecycleStatus.Suspended or AccountLifecycleStatus.Deleted)
                    {
                        this.logger.LogWarning("Blocked authenticated request for inactive account. UserId: {UserId}", userId);
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        return;
                    }
                }
            }

            await this.next(context);
        }
    }
}
