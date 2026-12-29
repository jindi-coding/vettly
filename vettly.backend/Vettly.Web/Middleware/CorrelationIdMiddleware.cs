// <copyright file="CorrelationIdMiddleware.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Web.Middleware
{
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Logging;

    /// <summary>
    /// Middleware that reads or generates a correlation ID for each request, propagates it through log scopes,
    /// and echoes it back in the response header.
    /// </summary>
    internal sealed class CorrelationIdMiddleware
    {
        /// <summary>The HTTP header name used to carry the correlation ID.</summary>
        public const string CorrelationHeader = "X-Correlation-ID";
        private readonly RequestDelegate next;
        private readonly ILogger<CorrelationIdMiddleware> logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="CorrelationIdMiddleware"/> class.
        /// </summary>
        /// <param name="next">The next middleware in the pipeline.</param>
        /// <param name="logger">Logger used to attach the correlation ID to structured log entries.</param>
        public CorrelationIdMiddleware(RequestDelegate next, ILogger<CorrelationIdMiddleware> logger)
        {
            this.next = next;
            this.logger = logger;
        }

        /// <summary>
        /// Extracts or creates the correlation ID, attaches it to the response header and log scope, then invokes the next middleware.
        /// </summary>
        /// <param name="context">The current HTTP context.</param>
        /// <returns>A task that completes when the request has been processed.</returns>
        public async Task InvokeAsync(HttpContext context)
        {
            var correlationId = GetOrCreateCorrelationId(context);
            context.Items[CorrelationHeader] = correlationId;
            context.TraceIdentifier = correlationId;

            context.Response.OnStarting(() =>
            {
                if (!context.Response.Headers.ContainsKey(CorrelationHeader))
                {
                    context.Response.Headers[CorrelationHeader] = correlationId;
                }

                return Task.CompletedTask;
            });

            using (this.logger.BeginScope(new Dictionary<string, object>
            {
                ["CorrelationId"] = correlationId,
            }))
            {
                await this.next(context);
            }
        }

        /// <summary>
        /// Returns the correlation ID from the incoming request header, or generates a new one if absent.
        /// </summary>
        /// <param name="context">The current HTTP context.</param>
        /// <returns>A non-empty correlation ID string.</returns>
        private static string GetOrCreateCorrelationId(HttpContext context)
        {
            if (context.Request.Headers.TryGetValue(CorrelationHeader, out var headerValue) && !string.IsNullOrWhiteSpace(headerValue))
            {
                return headerValue.ToString();
            }

            return Guid.NewGuid().ToString("N");
        }
    }
}
