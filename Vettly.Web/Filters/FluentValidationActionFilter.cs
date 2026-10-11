// <copyright file="FluentValidationActionFilter.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Web.Filters
{
    using FluentValidation;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Filters;
    using Vettly.Dto;
    using Vettly.Utilities;

    /// <summary>
    /// Action filter that runs FluentValidation validators for all action arguments before execution,
    /// returning a 400 Bad Request response with aggregated error messages when validation fails.
    /// </summary>
    internal sealed class FluentValidationActionFilter : IAsyncActionFilter
    {
        /// <summary>
        /// Validates all non-null action arguments and short-circuits with a 400 response if any fail.
        /// </summary>
        /// <param name="context">The executing action context containing the action arguments.</param>
        /// <param name="next">The delegate that executes the next filter or action.</param>
        /// <returns>A task that completes when the filter has finished executing.</returns>
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var messages = new List<string>();

            foreach (var argument in context.ActionArguments.Values.Where(value => value is not null))
            {
                var validatorType = typeof(IValidator<>).MakeGenericType(argument!.GetType());
                if (context.HttpContext.RequestServices.GetService(validatorType) is not IValidator validator)
                {
                    continue;
                }

                var validationContext = new ValidationContext<object>(argument);
                var result = await validator.ValidateAsync(validationContext, context.HttpContext.RequestAborted);

                if (!result.IsValid)
                {
                    messages.AddRange(result.Errors.Select(error => error.ErrorMessage));
                }
            }

            if (messages.Count > 0)
            {
                context.Result = new ObjectResult(new ResponseDto<object>
                {
                    Validation = new ValidationMessage
                    {
                        Code = StatusCodes.Status400BadRequest,
                        Messages = messages.Distinct().ToList(),
                    },
                })
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                };

                return;
            }

            await next();
        }
    }
}
