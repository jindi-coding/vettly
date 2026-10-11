// <copyright file="MiddlewareExtensions.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Web.ServiceExtensions
{
    using Microsoft.AspNetCore.Builder;
    using Vettly.Web.Middleware;

    /// <summary>
    /// Extension methods for adding custom middleware to the ASP.NET Core pipeline.
    /// </summary>
    internal static class MiddlewareExtensions
    {
        /// <summary>
        /// Adds the global unhandled exception handler middleware to the pipeline.
        /// </summary>
        /// <param name="app">The application builder.</param>
        /// <returns>The application builder, for chaining.</returns>
        public static IApplicationBuilder UseGlobalExceptionHandling(this IApplicationBuilder app)
        {
            return app.UseMiddleware<ExceptionHandlingMiddleware>();
        }

        /// <summary>
        /// Adds the correlation ID propagation middleware to the pipeline.
        /// </summary>
        /// <param name="app">The application builder.</param>
        /// <returns>The application builder, for chaining.</returns>
        public static IApplicationBuilder UseCorrelationId(this IApplicationBuilder app)
        {
            return app.UseMiddleware<CorrelationIdMiddleware>();
        }

        /// <summary>
        /// Adds the account status guard middleware that blocks requests from suspended or deleted accounts.
        /// </summary>
        /// <param name="app">The application builder.</param>
        /// <returns>The application builder, for chaining.</returns>
        public static IApplicationBuilder UseAccountStatusGuard(this IApplicationBuilder app)
        {
            return app.UseMiddleware<AccountStatusMiddleware>();
        }
    }
}
