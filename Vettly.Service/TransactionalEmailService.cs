// <copyright file="TransactionalEmailService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using System.Net.Http.Headers;
    using System.Net.Http.Json;
    using System.Text.Encodings.Web;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using Vettly.Dto.Configuration;
    using Vettly.Entities;
    using Vettly.Enums;
    using Vettly.Interface.Common;
    using Vettly.Interface.Services;

    internal class TransactionalEmailService(
        IHttpClientFactory httpClientFactory,
        IOptions<AppSettings> options,
        IUnitOfWork unitOfWork,
        ILogger<TransactionalEmailService> logger) : ITransactionalEmailService
    {
        public Task SendWorkerDocumentActionRequiredAsync(
            string? toEmail,
            string workerName,
            string itemName,
            VerificationStatus status,
            string note,
            string idempotencyKey,
            CancellationToken cancellationToken = default)
        {
            return this.SendActionRequiredAsync(
                toEmail,
                "WorkerDocumentActionRequired",
                workerName,
                itemName,
                status.ToString(),
                note,
                "Action required: re-upload your Vettly document",
                this.BuildLink("/worker/documents"),
                idempotencyKey,
                cancellationToken);
        }

        public Task SendWorkerCertificationActionRequiredAsync(
            string? toEmail,
            string workerName,
            string itemName,
            CertificationVerificationStatus status,
            string note,
            string idempotencyKey,
            CancellationToken cancellationToken = default)
        {
            return this.SendActionRequiredAsync(
                toEmail,
                "WorkerCertificationActionRequired",
                workerName,
                itemName,
                status.ToString(),
                note,
                "Action required: re-upload your Vettly certification",
                this.BuildLink("/worker/certifications"),
                idempotencyKey,
                cancellationToken);
        }

        public Task SendWelcomeEmailAsync(
            string? toEmail,
            string displayName,
            UserType userType,
            string idempotencyKey,
            CancellationToken cancellationToken = default)
        {
            var name = string.IsNullOrWhiteSpace(displayName) ? "there" : displayName;
            var isWorker = userType == UserType.Worker;
            var ctaLink = this.BuildLink(isWorker ? "/worker/verification-submit" : "/employer/search");
            var ctaLabel = isWorker ? "Start verification" : "Start hiring";
            var subject = isWorker
                ? "Welcome to Vettly — let's get you verified"
                : "Welcome to Vettly — hire people who've already been checked";

            var html = WrapBranded(BuildWelcomeHtml(name, isWorker, ctaLink, ctaLabel));
            var text = BuildWelcomeText(name, isWorker, ctaLink, ctaLabel);

            return this.SendEmailAsync(toEmail, "Welcome", subject, html, text, idempotencyKey, cancellationToken);
        }

        private static string BuildWelcomeHtml(string name, bool isWorker, string ctaLink, string ctaLabel)
        {
            var encoder = HtmlEncoder.Default;
            var intro = isWorker
                ? "Vettly is where verified workers get found. Prove who you are once — your ID, a selfie, and the certificates your work needs — and every employer after that can see it. No more photocopying the same documents for every gate, agency and new boss."
                : "Vettly is a workforce marketplace where every worker's ID, selfie and certificates are checked before they ever show up in your search results. A CV is a claim. A Vettly profile is a claim that's already been verified.";

            var steps = isWorker
                ? new[]
                {
                    ("Tell us what you do", "Driving, cleaning, security, trades and more. Pick your work and we'll tell you exactly which documents it needs — nothing extra."),
                    ("Send your documents once", "Photos from your phone are fine — flat surface, good light, all four corners in the frame."),
                    ("Get verified, get found", "Once you're approved you show up in employer searches with a verified badge, and employers pay to reach you — so only the serious ones do."),
                }
                : new[]
                {
                    ("Search by the work, not the CV", "Filter by occupation, area and the checks that matter to you. Every profile shows what's been verified and when it expires."),
                    ("Pay to reach the ones you want", "Contact details cost a view credit. That keeps casual scrapers out and means the people you unlock are being looked at with real intent."),
                    ("Send an offer with the terms in it", "The rate, hours, site and requirements go out in the request. They accept or decline, and you both rate the job when it ends."),
                };

            var stepsHtml = string.Empty;
            for (var i = 0; i < steps.Length; i++)
            {
                stepsHtml += $"""
                    <tr>
                      <td style="width:32px;vertical-align:top;padding:10px 12px 10px 0;">
                        <span style="display:inline-block;width:24px;height:24px;border-radius:50%;background-color:#16233B;color:#FFFFFF;font-size:12px;font-weight:700;text-align:center;line-height:24px;">{i + 1}</span>
                      </td>
                      <td style="vertical-align:top;padding:10px 0;">
                        <p style="margin:0;font-weight:600;color:#16233B;">{encoder.Encode(steps[i].Item1)}</p>
                        <p style="margin:4px 0 0;color:#4A5A72;font-size:14px;line-height:1.5;">{encoder.Encode(steps[i].Item2)}</p>
                      </td>
                    </tr>
                    """;
            }

            return $"""
                <p style="margin:0 0 6px;font-size:12px;font-weight:700;letter-spacing:0.08em;text-transform:uppercase;color:#0F9D71;">Welcome to Vettly</p>
                <h1 style="margin:0 0 16px;font-size:22px;line-height:1.3;color:#16233B;">Hi {encoder.Encode(name)}, good to have you here.</h1>
                <p style="margin:0 0 20px;">{intro}</p>
                <p style="margin:0 0 8px;font-weight:600;color:#16233B;">Here's how it works:</p>
                <table role="presentation" width="100%" cellpadding="0" cellspacing="0" style="margin:0 0 24px;">
                  {stepsHtml}
                </table>
                {Button(ctaLink, ctaLabel)}
                """;
        }

        private static string BuildWelcomeText(string name, bool isWorker, string ctaLink, string ctaLabel)
        {
            var intro = isWorker
                ? "Vettly is where verified workers get found. Prove who you are once - your ID, a selfie, and the certificates your work needs - and every employer after that can see it. No more photocopying the same documents for every gate, agency and new boss."
                : "Vettly is a workforce marketplace where every worker's ID, selfie and certificates are checked before they ever show up in your search results. A CV is a claim. A Vettly profile is a claim that's already been verified.";

            var steps = isWorker
                ? new[]
                {
                    "1. Tell us what you do - driving, cleaning, security, trades and more. We'll tell you exactly which documents it needs.",
                    "2. Send your documents once - photos from your phone are fine.",
                    "3. Get verified, get found - employers pay to reach you, so only the serious ones do.",
                }
                : new[]
                {
                    "1. Search by the work, not the CV - filter by occupation, area and the checks that matter to you.",
                    "2. Pay to reach the ones you want - contact details cost a view credit.",
                    "3. Send an offer with the terms in it - rate, hours, site and requirements, then rate each other when the job ends.",
                };

            return $"""
                Hi {name}, good to have you here.

                {intro}

                Here's how it works:
                {string.Join("\n", steps)}

                {ctaLabel}: {ctaLink}
                """;
        }

        public Task SendWorkerProfileApprovedAsync(
            string? toEmail,
            string workerName,
            string idempotencyKey,
            CancellationToken cancellationToken = default)
        {
            var name = string.IsNullOrWhiteSpace(workerName) ? "there" : workerName;
            var statusLink = this.BuildLink("/worker/verification-status");
            var encoder = HtmlEncoder.Default;

            var html = WrapBranded($"""
                <p style="margin:0 0 6px;font-size:12px;font-weight:700;letter-spacing:0.08em;text-transform:uppercase;color:#0F9D71;">You're verified</p>
                <h1 style="margin:0 0 16px;font-size:22px;line-height:1.3;color:#16233B;">Hi {encoder.Encode(name)}, you're verified.</h1>
                <p style="margin:0 0 16px;">We've checked everything you sent in and it's all approved. You now show up in employer searches with a verified badge, and employers pay to reach you — so only the serious ones do.</p>
                <p style="margin:0 0 20px;">The tick is dated. We'll let you know before it's due to expire, and you can renew it yourself when that happens.</p>
                {Button(statusLink, "View your verification")}
                """);
            var text = $"""
                Hi {name}, you're verified.

                We've checked everything you sent in and it's all approved. You now show up in employer searches with a verified badge, and employers pay to reach you - so only the serious ones do.

                The tick is dated. We'll let you know before it's due to expire, and you can renew it yourself when that happens.

                {statusLink}
                """;

            return this.SendEmailAsync(toEmail, "WorkerProfileApproved", "You're verified on Vettly", html, text, idempotencyKey, cancellationToken);
        }

        public Task SendEmployerProfileApprovedAsync(
            string? toEmail,
            string employerName,
            string idempotencyKey,
            CancellationToken cancellationToken = default)
        {
            var name = string.IsNullOrWhiteSpace(employerName) ? "there" : employerName;
            var searchLink = this.BuildLink("/employer/search");
            var encoder = HtmlEncoder.Default;

            var html = WrapBranded($"""
                <p style="margin:0 0 6px;font-size:12px;font-weight:700;letter-spacing:0.08em;text-transform:uppercase;color:#0F9D71;">You're verified</p>
                <h1 style="margin:0 0 16px;font-size:22px;line-height:1.3;color:#16233B;">Hi {encoder.Encode(name)}, you're verified.</h1>
                <p style="margin:0 0 16px;">We've checked everything you sent in and it's all approved. You can now unlock worker profiles and send hire requests.</p>
                <p style="margin:0 0 20px;">Every worker you find has already been through the same check on their side, so you're both starting from the same place.</p>
                {Button(searchLink, "Start hiring")}
                """);
            var text = $"""
                Hi {name}, you're verified.

                We've checked everything you sent in and it's all approved. You can now unlock worker profiles and send hire requests.

                Every worker you find has already been through the same check on their side, so you're both starting from the same place.

                {searchLink}
                """;

            return this.SendEmailAsync(toEmail, "EmployerProfileApproved", "You're verified on Vettly — start hiring", html, text, idempotencyKey, cancellationToken);
        }

        public Task SendSubscriptionRenewalReminderAsync(
            string? toEmail,
            string employerName,
            string? planName,
            int daysUntilExpiry,
            bool isUrgent,
            string idempotencyKey,
            CancellationToken cancellationToken = default)
        {
            var planLabel = string.IsNullOrWhiteSpace(planName) ? "subscription" : $"{planName} plan";
            var verb = isUrgent ? "expires" : "is due for renewal";
            var subject = isUrgent
                ? $"Action needed: your Vettly plan expires in {daysUntilExpiry} day(s)"
                : $"Reminder: your Vettly plan renews in {daysUntilExpiry} day(s)";
            var renewLink = this.BuildLink("/employer/billing");
            var encoder = HtmlEncoder.Default;

            var html = WrapBranded($"""
                <p>Hi {encoder.Encode(employerName)},</p>
                <p>Your Vettly {encoder.Encode(planLabel)} {verb} in <strong>{daysUntilExpiry} day(s)</strong>.</p>
                <p>Renew now to keep uninterrupted access to worker profiles and hiring tools.</p>
                {Button(renewLink, "Renew your plan")}
                """);
            var text = $"""
                Hi {employerName},

                Your Vettly {planLabel} {verb} in {daysUntilExpiry} day(s).

                Renew now: {renewLink}
                """;

            return this.SendEmailAsync(toEmail, "SubscriptionRenewalReminder", subject, html, text, idempotencyKey, cancellationToken);
        }

        public Task SendWorkerAccessRenewalReminderAsync(
            string? toEmail,
            string workerName,
            string? planName,
            int daysUntilExpiry,
            bool isUrgent,
            string idempotencyKey,
            CancellationToken cancellationToken = default)
        {
            var planLabel = string.IsNullOrWhiteSpace(planName) ? "access" : $"{planName} access";
            var verb = isUrgent ? "expires" : "is due for renewal";
            var subject = isUrgent
                ? $"Action needed: your Vettly {planLabel} expires in {daysUntilExpiry} day(s)"
                : $"Reminder: your Vettly {planLabel} renews in {daysUntilExpiry} day(s)";
            var renewLink = this.BuildLink("/worker/billing");
            var encoder = HtmlEncoder.Default;

            var html = WrapBranded($"""
                <p>Hi {encoder.Encode(workerName)},</p>
                <p>Your Vettly {encoder.Encode(planLabel)} {verb} in <strong>{daysUntilExpiry} day(s)</strong>.</p>
                <p>Renew now to stay visible to employers on Vettly.</p>
                {Button(renewLink, "Renew your access")}
                """);
            var text = $"""
                Hi {workerName},

                Your Vettly {planLabel} {verb} in {daysUntilExpiry} day(s).

                Renew now: {renewLink}
                """;

            return this.SendEmailAsync(toEmail, "WorkerAccessRenewalReminder", subject, html, text, idempotencyKey, cancellationToken);
        }

        public Task SendHireRequestSubmittedEmailAsync(
            string? toEmail,
            string employerName,
            string workerName,
            string idempotencyKey,
            CancellationToken cancellationToken = default)
        {
            var requestsLink = this.BuildLink("/worker/hire-requests");
            var encoder = HtmlEncoder.Default;

            var html = WrapBranded($"""
                <p>Hi {encoder.Encode(workerName)},</p>
                <p><strong>{encoder.Encode(employerName)}</strong> has sent you a hire request on Vettly.</p>
                <p>Review the details and respond to let them know if you're interested.</p>
                {Button(requestsLink, "View hire request")}
                """);
            var text = $"""
                Hi {workerName},

                {employerName} has sent you a hire request on Vettly.

                Review the details and respond to let them know if you're interested.

                {requestsLink}
                """;

            return this.SendEmailAsync(toEmail, "HireRequestSubmitted", $"{employerName} sent you a hire request", html, text, idempotencyKey, cancellationToken);
        }

        public Task SendHireRequestAcceptedEmailAsync(
            string? toEmail,
            string employerName,
            string workerName,
            string idempotencyKey,
            CancellationToken cancellationToken = default)
        {
            var requestsLink = this.BuildLink("/employer/hire-requests");
            var encoder = HtmlEncoder.Default;

            var html = WrapBranded($"""
                <p>Hi {encoder.Encode(employerName)},</p>
                <p>Good news — <strong>{encoder.Encode(workerName)}</strong> has accepted your hire request.</p>
                <p>Head over to Vettly to start the hiring process.</p>
                {Button(requestsLink, "View hire request")}
                """);
            var text = $"""
                Hi {employerName},

                Good news — {workerName} has accepted your hire request.

                Head over to Vettly to start the hiring process.

                {requestsLink}
                """;

            return this.SendEmailAsync(toEmail, "HireRequestAccepted", $"{workerName} accepted your hire request", html, text, idempotencyKey, cancellationToken);
        }

        public Task SendHireRequestCompletedEmailAsync(
            string? toEmail,
            string employerName,
            string workerName,
            string reviewPath,
            string idempotencyKey,
            CancellationToken cancellationToken = default)
        {
            var reviewLink = this.BuildLink(reviewPath);
            var encoder = HtmlEncoder.Default;

            var html = WrapBranded($"""
                <p>Hi {encoder.Encode(employerName)},</p>
                <p>Your engagement with <strong>{encoder.Encode(workerName)}</strong> has been marked as completed.</p>
                <p>Let us know how it went — your review helps other employers on Vettly.</p>
                {Button(reviewLink, "Leave a review")}
                """);
            var text = $"""
                Hi {employerName},

                Your engagement with {workerName} has been marked as completed.

                Let us know how it went — your review helps other employers on Vettly.

                {reviewLink}
                """;

            return this.SendEmailAsync(toEmail, "HireRequestCompleted", "Your Vettly engagement is complete", html, text, idempotencyKey, cancellationToken);
        }

        /// <summary>Matches the weights the app loads via next/font/google in Vettly-fe/src/pages/_app.tsx (Plus_Jakarta_Sans, latin subset).</summary>
        private const string FontFamilyStack = "'Plus Jakarta Sans','Segoe UI',Helvetica,Arial,sans-serif";

        private const string FontFaceStyle = """
            <style>
              @font-face {
                font-family: 'Plus Jakarta Sans';
                font-style: normal;
                font-weight: 400;
                font-display: swap;
                src: url(https://fonts.gstatic.com/s/plusjakartasans/v12/LDIbaomQNQcsA88c7O9yZ4KMCoOg4IA6-91aHEjcWuA_qU79TR_V.woff2) format('woff2');
              }
              @font-face {
                font-family: 'Plus Jakarta Sans';
                font-style: normal;
                font-weight: 500;
                font-display: swap;
                src: url(https://fonts.gstatic.com/s/plusjakartasans/v12/LDIbaomQNQcsA88c7O9yZ4KMCoOg4IA6-91aHEjcWuA_m079TR_V.woff2) format('woff2');
              }
              @font-face {
                font-family: 'Plus Jakarta Sans';
                font-style: normal;
                font-weight: 600;
                font-display: swap;
                src: url(https://fonts.gstatic.com/s/plusjakartasans/v12/LDIbaomQNQcsA88c7O9yZ4KMCoOg4IA6-91aHEjcWuA_d0n9TR_V.woff2) format('woff2');
              }
              @font-face {
                font-family: 'Plus Jakarta Sans';
                font-style: normal;
                font-weight: 700;
                font-display: swap;
                src: url(https://fonts.gstatic.com/s/plusjakartasans/v12/LDIbaomQNQcsA88c7O9yZ4KMCoOg4IA6-91aHEjcWuA_Tkn9TR_V.woff2) format('woff2');
              }
              @font-face {
                font-family: 'Plus Jakarta Sans';
                font-style: normal;
                font-weight: 800;
                font-display: swap;
                src: url(https://fonts.gstatic.com/s/plusjakartasans/v12/LDIbaomQNQcsA88c7O9yZ4KMCoOg4IA6-91aHEjcWuA_KUn9TR_V.woff2) format('woff2');
              }
            </style>
            """;

        private static string WrapBranded(string bodyHtml)
        {
            return $"""
                <!doctype html>
                <html lang="en">
                <head>
                <meta charset="utf-8">
                <meta name="viewport" content="width=device-width, initial-scale=1.0">
                <title>Vettly</title>
                {FontFaceStyle}
                </head>
                <body style="margin:0;padding:0;background-color:#E9F1EA;">
                <div style="background-color:#E9F1EA;padding:32px 16px;font-family:{FontFamilyStack};">
                  <table role="presentation" width="100%" style="max-width:480px;margin:0 auto;background-color:#FFFFFF;border-radius:12px;overflow:hidden;">
                    <tr>
                      <td style="background-color:#16233B;padding:24px 32px;font-family:{FontFamilyStack};">
                        <span style="color:#FFFFFF;font-size:20px;font-weight:600;letter-spacing:0.02em;">Vettly</span>
                      </td>
                    </tr>
                    <tr>
                      <td style="padding:32px;color:#16233B;font-size:15px;line-height:1.6;font-family:{FontFamilyStack};">
                        {bodyHtml}
                      </td>
                    </tr>
                    <tr>
                      <td style="padding:16px 32px;background-color:#E9F1EA;color:#4A5A72;font-size:12px;font-family:{FontFamilyStack};">
                        Vettly &middot; Workforce marketplace &middot; vettly.co.za
                      </td>
                    </tr>
                  </table>
                </div>
                </body>
                </html>
                """;
        }

        private static string Button(string href, string label)
        {
            var encoder = HtmlEncoder.Default;
            return $"""<p><a href="{encoder.Encode(href)}" style="display:inline-block;margin-top:8px;padding:12px 24px;background-color:#0F9D71;color:#FFFFFF;text-decoration:none;border-radius:8px;font-weight:600;font-family:{FontFamilyStack};">{encoder.Encode(label)}</a></p>""";
        }

        private static string BuildHtml(
            string workerName,
            string itemName,
            string status,
            string note,
            string uploadLink)
        {
            var encoder = HtmlEncoder.Default;
            var body = $"""
                <p>Hi {encoder.Encode(workerName)},</p>
                <p>Your Vettly review item needs attention.</p>
                <p><strong>Item:</strong> {encoder.Encode(itemName)}<br>
                <strong>Status:</strong> {encoder.Encode(status)}<br>
                <strong>Note:</strong> {encoder.Encode(note)}</p>
                {Button(uploadLink, "Upload a replacement")}
                """;
            return WrapBranded(body);
        }

        private static string BuildText(
            string workerName,
            string itemName,
            string status,
            string note,
            string uploadLink)
        {
            return $"""
                Hi {workerName},

                Your Vettly review item needs attention.

                Item: {itemName}
                Status: {status}
                Note: {note}

                Upload a replacement: {uploadLink}
                """;
        }

        private Task SendActionRequiredAsync(
            string? toEmail,
            string emailType,
            string workerName,
            string itemName,
            string status,
            string note,
            string subject,
            string uploadLink,
            string idempotencyKey,
            CancellationToken cancellationToken)
        {
            var html = BuildHtml(workerName, itemName, status, note, uploadLink);
            var text = BuildText(workerName, itemName, status, note, uploadLink);
            return this.SendEmailAsync(toEmail, emailType, subject, html, text, idempotencyKey, cancellationToken);
        }

        private async Task SendEmailAsync(
            string? toEmail,
            string emailType,
            string subject,
            string html,
            string text,
            string idempotencyKey,
            CancellationToken cancellationToken)
        {
            var email = this.ResolveSettings();
            if (string.IsNullOrWhiteSpace(toEmail) ||
                string.IsNullOrWhiteSpace(email.ResendApiKey) ||
                string.IsNullOrWhiteSpace(email.FromAddress))
            {
                logger.LogInformation(
                    "Skipping transactional email {IdempotencyKey}; recipient or Resend settings are missing.",
                    idempotencyKey);
                await this.RecordEmailLogAsync(
                    toEmail ?? string.Empty,
                    emailType,
                    subject,
                    idempotencyKey,
                    success: false,
                    "Skipped: recipient or Resend settings are missing.",
                    cancellationToken);
                return;
            }

            var from = string.IsNullOrWhiteSpace(email.FromName)
                ? email.FromAddress
                : $"{email.FromName} <{email.FromAddress}>";
            var payload = new
            {
                from,
                to = new[] { toEmail },
                subject,
                html,
                text,
            };

            using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.resend.com/emails")
            {
                Content = JsonContent.Create(payload),
            };
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", email.ResendApiKey);
            request.Headers.TryAddWithoutValidation("Idempotency-Key", idempotencyKey);

            using var client = httpClientFactory.CreateClient();
            using var response = await client.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync(cancellationToken);
                logger.LogWarning(
                    "Resend email request failed for {IdempotencyKey} with {StatusCode}: {Body}",
                    idempotencyKey,
                    response.StatusCode,
                    body);
                await this.RecordEmailLogAsync(toEmail, emailType, subject, idempotencyKey, success: false, body, cancellationToken);
                return;
            }

            await this.RecordEmailLogAsync(toEmail, emailType, subject, idempotencyKey, success: true, string.Empty, cancellationToken);
        }

        private async Task RecordEmailLogAsync(
            string toEmail,
            string emailType,
            string subject,
            string idempotencyKey,
            bool success,
            string errorMessage,
            CancellationToken cancellationToken)
        {
            try
            {
                await unitOfWork.EmailLogRepository.CreateAsync(
                    new EmailLogEntity
                    {
                        RecipientEmail = toEmail,
                        EmailType = emailType,
                        Subject = subject,
                        Success = success,
                        ErrorMessage = errorMessage.Length > 2000 ? errorMessage[..2000] : errorMessage,
                        IdempotencyKey = idempotencyKey,
                        CreatedUser = "system",
                        CreatedDate = DateTime.UtcNow,
                        IsActive = true,
                    },
                    0,
                    cancellationToken);
                await unitOfWork.Commit(cancellationToken);
            }
            catch (Exception exception)
            {
                logger.LogWarning(exception, "Failed to persist email log entry for {IdempotencyKey}.", idempotencyKey);
            }
        }

        private string BuildLink(string path)
        {
            var baseUrl = this.ResolveSettings().FrontendBaseUrl;
            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                baseUrl = "http://localhost:3000";
            }

            return $"{baseUrl.TrimEnd('/')}{path}";
        }

        private EmailSettings ResolveSettings()
        {
            var configured = options.Value.Email;
            return new EmailSettings
            {
                ResendApiKey = Environment.GetEnvironmentVariable("RESEND_API_KEY") ?? configured.ResendApiKey,
                FromName = Environment.GetEnvironmentVariable("EMAIL_FROM_NAME") ?? configured.FromName,
                FromAddress = Environment.GetEnvironmentVariable("EMAIL_FROM_ADDRESS") ?? configured.FromAddress,
                FrontendBaseUrl = Environment.GetEnvironmentVariable("FRONTEND_BASE_URL") ?? configured.FrontendBaseUrl,
            };
        }
    }
}
