// <copyright file="ExceptionHandlingMiddleware.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Web.Middleware
{
    using System.Net;
    using System.Text.Json;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Logging;

    /// <summary>
    /// Middleware that catches all unhandled exceptions, logs them with the correlation ID, and returns a
    /// structured RFC 7807 problem-detail JSON response with HTTP 500.
    /// </summary>
    internal sealed class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate next;
        private readonly ILogger<ExceptionHandlingMiddleware> logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="ExceptionHandlingMiddleware"/> class.
        /// </summary>
        /// <param name="next">The next middleware in the pipeline.</param>
        /// <param name="logger">Logger for recording unhandled exceptions.</param>
        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            this.next = next;
            this.logger = logger;
        }

        /// <summary>
        /// Invokes the next middleware and handles any unhandled exception that escapes it.
        /// </summary>
        /// <param name="context">The current HTTP context.</param>
        /// <returns>A task that completes when the request has been processed or the exception handled.</returns>
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await this.next(context);
            }
            catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
            {
                this.logger.LogInformation("Request was cancelled by the client.");
            }
            catch (Exception exception)
            {
                var correlationId = context.Items[CorrelationIdMiddleware.CorrelationHeader] as string ?? context.TraceIdentifier;
                this.logger.LogError(exception, "Unhandled exception occurred. CorrelationId: {CorrelationId}", correlationId);
                await HandleExceptionAsync(context, correlationId);
            }
        }

        /// <summary>
        /// Writes a 500 Internal Server Error problem-detail response to the HTTP context.
        /// </summary>
        /// <param name="context">The current HTTP context.</param>
        /// <param name="correlationId">The correlation ID to embed in the response for client support queries.</param>
        /// <returns>A task representing the async write operation.</returns>
        private static Task HandleExceptionAsync(HttpContext context, string correlationId)
        {
            context.Response.Clear();
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/problem+json";
            context.Response.Headers[CorrelationIdMiddleware.CorrelationHeader] = correlationId;

            var problem = new
            {
                type = "https://httpstatuses.com/500",
                title = "An unexpected error occurred.",
                status = context.Response.StatusCode,
                detail = "Contact support with the correlation id.",
                instance = context.Request.Path.Value,
                correlationId,
            };

            var json = JsonSerializer.Serialize(problem, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            return context.Response.WriteAsync(json);
        }
    }
}
