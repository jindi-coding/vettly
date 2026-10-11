// <copyright file="AdminEmailLogService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service;

using Microsoft.Extensions.Logging;
using Vettly.Dto;
using Vettly.Dto.Response;
using Vettly.Interface.Repositories;
using Vettly.Interface.Services;
using Vettly.Utilities;

/// <summary>
/// Provides admin-facing access to the transactional email send history.
/// </summary>
internal class AdminEmailLogService(
    ILogger<AdminEmailLogService> logger,
    IEmailLogRepository emailLogRepository) : IAdminEmailLogService
{
    private const int MaxResults = 500;

    /// <inheritdoc/>
    public async Task<ResponseDto<List<EmailLogResponseDto>>> GetRecentAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var logs = await emailLogRepository.GetRecentAsync(MaxResults, cancellationToken);
            var result = logs.Select(log => new EmailLogResponseDto
            {
                Id = log.Id,
                RecipientEmail = log.RecipientEmail,
                EmailType = log.EmailType,
                Subject = log.Subject,
                Success = log.Success,
                ErrorMessage = log.ErrorMessage,
                SentAt = log.CreatedDate,
            }).ToList();

            return new ResponseDto<List<EmailLogResponseDto>>
            {
                Data = result,
                Validation = CustomValidation.Successful,
            };
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An error occurred while retrieving the email log.");
            return new ResponseDto<List<EmailLogResponseDto>> { Validation = CustomValidation.InternalServerError };
        }
    }
}
