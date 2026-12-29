// <copyright file="VerifyNowClient.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using System.Net;
    using System.Net.Http.Json;
    using System.Text.Json;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using Vettly.Dto.Configuration;
    using Vettly.Enums;
    using Vettly.Interface.Services.Verification;

    internal sealed class VerifyNowClient(
        HttpClient httpClient,
        IOptions<VerifyNowOptions> options,
        ILogger<VerifyNowClient> logger) : IVerificationProvider, IVerifyNowClient
    {
        private const string VerifyPath = "verify";
        private const string FaceMatchPath = "facematch";
        private const string IdDocumentVerifyPath = "id-document-verify";
        private const string PassiveLivenessPath = "passive-liveness";
        private const string CipcPath = "cipc";
        private const string AmlScreeningPath = "aml-screening";
        private const string BankAccountVerificationPath = "bank-account-verification";
        private const string VehiclePath = "vehicle";
        private readonly VerifyNowOptions options = options.Value;

        public string ProviderName => "VerifyNow";

        public IReadOnlyCollection<VerificationCheckType> SupportedCheckTypes { get; } =
        [
            VerificationCheckType.SAID,
            VerificationCheckType.AliveDeathStatus,
            VerificationCheckType.FaceMatch,
            VerificationCheckType.HomeAffairsIdPhoto,
            VerificationCheckType.PassportOcr,
            VerificationCheckType.IdDocumentOcr,
            VerificationCheckType.DriversLicenseOcr,
            VerificationCheckType.FaceMatchStandard,
            VerificationCheckType.FaceMatchVerified,
            VerificationCheckType.PassiveLiveness,
            VerificationCheckType.CipcCompanyMatch,
            VerificationCheckType.AmlPepScreening,
            VerificationCheckType.BankAccountVerification,
            VerificationCheckType.VehicleLookup
        ];

        public async Task<VerificationProviderResult> VerifySaIdAsync(
            string idNumber,
            string idempotencyKey,
            CancellationToken cancellationToken = default)
        {
            return await this.SendVerifyNowRequestAsync(
                "said_verification",
                idempotencyKey,
                new { idNumber },
                idNumber,
                cancellationToken);
        }

        public async Task<VerificationProviderResult> VerifyAliveDeathStatusAsync(
            string idNumber,
            string idempotencyKey,
            CancellationToken cancellationToken = default)
        {
            return await this.SendVerifyNowRequestAsync(
                "home_affairs_real_time_idv",
                idempotencyKey,
                new { idNumber },
                idNumber,
                cancellationToken);
        }

        public async Task<VerificationProviderResult> VerifyIdentityAndAliveAsync(
            string idNumber,
            string idempotencyKey,
            CancellationToken cancellationToken = default)
        {
            var result = await this.SendVerifyNowRequestAsync(
                "home_affairs_real_time_idv",
                idempotencyKey,
                new { idNumber },
                idNumber,
                cancellationToken);

            PopulateIdentityAndAliveFields(result);
            return result;
        }

        public async Task<VerificationProviderResult> VerifyFaceMatchAsync(
            string idNumber,
            string selfieImage,
            string idempotencyKey,
            CancellationToken cancellationToken = default)
        {
            return await this.VerifyFaceMatchHomeAffairsAsync(idNumber, selfieImage, idempotencyKey, cancellationToken);
        }

        public async Task<VerificationProviderResult> GetHomeAffairsIdPhotoAsync(
            string idNumber,
            string idempotencyKey,
            CancellationToken cancellationToken = default)
        {
            return await this.SendVerifyNowRequestAsync(
                "home_affairs_id_photo",
                idempotencyKey,
                new { idNumber },
                idNumber,
                cancellationToken);
        }

        public async Task<VerificationProviderResult> VerifyIdDocumentAsync(
            string documentType,
            string issuingCountry,
            string frontImageBase64,
            string? backImageBase64,
            string idempotencyKey,
            CancellationToken cancellationToken = default)
        {
            return await this.SendVerifyNowRequestAsync(
                IdDocumentVerifyPath,
                "id_document_verification",
                idempotencyKey,
                new
                {
                    bundle = "id_document_verification",
                    front_image_base64 = NormalizeBase64Image(frontImageBase64),
                    back_image_base64 = NormalizeBase64Image(backImageBase64 ?? string.Empty),
                    document_type = documentType,
                    issuing_country = issuingCountry,
                },
                documentType,
                cancellationToken,
                includeReportType: false);
        }

        public async Task<VerificationProviderResult> VerifyFaceMatchHomeAffairsAsync(
            string idNumber,
            string selfieImageBase64,
            string idempotencyKey,
            CancellationToken cancellationToken = default)
        {
            return await this.SendVerifyNowRequestAsync(
                FaceMatchPath,
                "facematch",
                idempotencyKey,
                new
                {
                    bundle = "facematch",
                    id_number = idNumber,
                    selfie_image_base64 = NormalizeBase64Image(selfieImageBase64),
                },
                idNumber,
                cancellationToken,
                includeReportType: false);
        }

        public async Task<VerificationProviderResult> VerifyFaceMatchStandardAsync(
            string selfieImageBase64,
            string referenceImageBase64,
            string idempotencyKey,
            CancellationToken cancellationToken = default)
        {
            return await this.SendVerifyNowRequestAsync(
                FaceMatchPath,
                "facematch_standard",
                idempotencyKey,
                new
                {
                    bundle = "facematch_standard",
                    selfie_image_base64 = NormalizeBase64Image(selfieImageBase64),
                    reference_image_base64 = NormalizeBase64Image(referenceImageBase64),
                },
                "reference",
                cancellationToken,
                includeReportType: false);
        }

        public async Task<VerificationProviderResult> VerifyFaceMatchVerifiedAsync(
            string idNumber,
            string selfieImageBase64,
            string referenceImageBase64,
            string idempotencyKey,
            CancellationToken cancellationToken = default)
        {
            return await this.SendVerifyNowRequestAsync(
                FaceMatchPath,
                "facematch_verified",
                idempotencyKey,
                new
                {
                    bundle = "facematch_verified",
                    selfie_image_base64 = NormalizeBase64Image(selfieImageBase64),
                    reference_image_base64 = NormalizeBase64Image(referenceImageBase64),
                    id_number = idNumber,
                },
                idNumber,
                cancellationToken,
                includeReportType: false);
        }

        public async Task<VerificationProviderResult> VerifyPassiveLivenessAsync(
            string imageBase64,
            string idempotencyKey,
            CancellationToken cancellationToken = default)
        {
            return await this.SendVerifyNowRequestAsync(
                PassiveLivenessPath,
                "passive_liveness",
                idempotencyKey,
                new { image_base64 = NormalizeBase64Image(imageBase64) },
                "biometric",
                cancellationToken,
                includeReportType: false);
        }

        public async Task<VerificationProviderResult> VerifyCipcCompanyMatchAsync(
            string registrationNumber,
            string? vatNumber,
            string? solePropIdNumber,
            string idempotencyKey,
            CancellationToken cancellationToken = default)
        {
            return await this.SendVerifyNowRequestAsync(
                CipcPath,
                "cipc_company_match",
                idempotencyKey,
                new
                {
                    reportType = "cipc_company_match",
                    registration_number = registrationNumber,
                    vat_number = vatNumber ?? string.Empty,
                    sole_prop_id_number = solePropIdNumber ?? string.Empty,
                },
                registrationNumber,
                cancellationToken,
                includeReportType: false);
        }

        public async Task<VerificationProviderResult> RunAmlScreeningAsync(
            string name,
            int entity,
            string country,
            string dataset,
            string idempotencyKey,
            CancellationToken cancellationToken = default)
        {
            return await this.SendVerifyNowRequestAsync(
                AmlScreeningPath,
                "aml_screening",
                idempotencyKey,
                new { name, entity, country, dataset },
                name,
                cancellationToken,
                includeReportType: false);
        }

        public async Task<VerificationProviderResult> VerifyBankAccountAsync(
            string type,
            string? firstName,
            string surname,
            string identityNumber,
            string identityType,
            string bankAccountNumber,
            string bankBranchCode,
            string bankAccountType,
            string idempotencyKey,
            CancellationToken cancellationToken = default)
        {
            return await this.SendVerifyNowRequestAsync(
                BankAccountVerificationPath,
                "bank_account_verification",
                idempotencyKey,
                new
                {
                    type,
                    firstName = firstName ?? string.Empty,
                    surname,
                    identityNumber,
                    identityType,
                    bankAccountNumber,
                    bankBranchCode,
                    bankAccountType,
                },
                identityNumber,
                cancellationToken,
                includeReportType: false);
        }

        public async Task<VerificationProviderResult> VerifyVehicleLookupAsync(
            string? registrationNumber,
            string? vin,
            string idempotencyKey,
            CancellationToken cancellationToken = default)
        {
            return await this.SendVerifyNowRequestAsync(
                VehiclePath,
                "vehicle_lookup",
                idempotencyKey,
                new
                {
                    bundle = "vehicle_lookup",
                    registrationNumber = registrationNumber ?? string.Empty,
                    vin = vin ?? string.Empty,
                },
                registrationNumber ?? vin ?? "vehicle",
                cancellationToken,
                includeReportType: false);
        }

        internal static string MaskIdNumber(string idNumber)
        {
            return string.IsNullOrWhiteSpace(idNumber) || idNumber.Length <= 6
                ? "*******"
                : string.Concat(idNumber.AsSpan(0, 6), "*******");
        }

        private static string NormalizeBase64Image(string image)
        {
            if (string.IsNullOrWhiteSpace(image))
            {
                return string.Empty;
            }

            const string base64Marker = ";base64,";
            var markerIndex = image.IndexOf(base64Marker, StringComparison.OrdinalIgnoreCase);
            return markerIndex >= 0
                ? image[(markerIndex + base64Marker.Length)..]
                : image;
        }

        private static VerificationProviderResult CreateResult(HttpStatusCode statusCode, string rawJson)
        {
            var result = new VerificationProviderResult
            {
                HttpStatusCode = (int)statusCode,
                RawJson = rawJson,
                Success = statusCode == HttpStatusCode.OK,
                IsTemporaryFailure = statusCode is HttpStatusCode.TooManyRequests or HttpStatusCode.InternalServerError,
                Status = statusCode.ToString(),
                Message = statusCode switch
                {
                    HttpStatusCode.OK => "Verification completed.",
                    HttpStatusCode.BadRequest => "VerifyNow rejected the request.",
                    HttpStatusCode.Unauthorized => "VerifyNow API key was rejected.",
                    HttpStatusCode.PaymentRequired => "VerifyNow credits are insufficient.",
                    HttpStatusCode.Conflict => "VerifyNow idempotency conflict.",
                    HttpStatusCode.TooManyRequests => "VerifyNow rate limit reached.",
                    HttpStatusCode.InternalServerError => "VerifyNow server error.",
                    _ => "VerifyNow returned an unexpected response.",
                },
            };

            TryPopulateProviderIds(result, rawJson);
            return result;
        }

        private static void TryPopulateProviderIds(VerificationProviderResult result, string rawJson)
        {
            if (string.IsNullOrWhiteSpace(rawJson))
            {
                return;
            }

            try
            {
                using var document = JsonDocument.Parse(rawJson);
                var root = document.RootElement;
                var data = root.TryGetProperty("data", out var dataElement) && dataElement.ValueKind == JsonValueKind.Object
                    ? dataElement
                    : root;
                var meta = root.TryGetProperty("meta", out var metaElement) && metaElement.ValueKind == JsonValueKind.Object
                    ? metaElement
                    : root;

                result.RequestId = TryGetString(root, "requestId")
                    ?? TryGetString(root, "request_id")
                    ?? TryGetString(root, "id")
                    ?? TryGetString(meta, "requestId")
                    ?? TryGetString(meta, "request_id")
                    ?? TryFindString(root, "requestId")
                    ?? TryFindString(root, "request_id");
                result.TransactionId = TryGetString(root, "transaction_id")
                    ?? TryGetString(root, "transactionId")
                    ?? TryGetString(root, "reference")
                    ?? TryGetString(data, "transaction_id")
                    ?? TryGetString(data, "transactionId")
                    ?? TryGetString(data, "reference")
                    ?? TryFindString(root, "transaction_id")
                    ?? TryFindString(root, "transactionId")
                    ?? TryFindString(root, "reference");
                result.Message = TryGetString(root, "message")
                    ?? TryGetString(data, "message")
                    ?? TryGetString(root, "error")
                    ?? TryFindString(root, "message")
                    ?? TryFindString(root, "error")
                    ?? result.Message;
                result.ConfidenceScore = TryGetDecimal(data, "confidenceScore")
                    ?? TryGetDecimal(data, "confidence")
                    ?? TryGetDecimal(root, "confidenceScore")
                    ?? TryGetDecimal(root, "confidence")
                    ?? TryFindDecimal(root, "confidenceScore")
                    ?? TryFindDecimal(root, "confidence");
                result.RemainingCredits = TryGetDecimal(root, "remainingCredits")
                    ?? TryGetDecimal(root, "remaining_credits")
                    ?? TryGetDecimal(meta, "remainingCredits")
                    ?? TryGetDecimal(meta, "remaining_credits")
                    ?? TryFindDecimal(root, "remainingCredits")
                    ?? TryFindDecimal(root, "remaining_credits");

                var matched = TryGetBoolean(data, "matched")
                    ?? TryGetBoolean(data, "isMatch")
                    ?? TryGetBoolean(root, "matched")
                    ?? TryGetBoolean(root, "isMatch")
                    ?? TryFindBoolean(root, "matched")
                    ?? TryFindBoolean(root, "isMatch");
                if (matched == false)
                {
                    result.Success = false;
                    result.Status = "NoMatch";
                    result.Message = string.IsNullOrWhiteSpace(result.Message)
                        ? "VerifyNow completed the face match and did not find a match."
                        : result.Message;
                }

                var providerSuccess = TryGetBoolean(root, "success");
                if (providerSuccess == false)
                {
                    result.Success = false;
                    result.Status = "ProviderRejected";
                    result.Message = string.IsNullOrWhiteSpace(result.Message)
                        ? "VerifyNow rejected the request."
                        : result.Message;
                }
            }
            catch (JsonException)
            {
                result.Message = string.IsNullOrWhiteSpace(result.Message)
                    ? "VerifyNow returned a non-JSON response."
                    : result.Message;
            }
        }

        private static bool IsExplicitNoMatch(string? idNoMatchStatus)
        {
            if (string.IsNullOrWhiteSpace(idNoMatchStatus))
            {
                return false;
            }

            var normalized = idNoMatchStatus.Trim().Replace("_", string.Empty).Replace("-", string.Empty).Replace(" ", string.Empty);
            return normalized.Equals("nomatch", StringComparison.OrdinalIgnoreCase)
                || normalized.Equals("notmatched", StringComparison.OrdinalIgnoreCase)
                || normalized.Equals("mismatch", StringComparison.OrdinalIgnoreCase)
                || normalized.Equals("false", StringComparison.OrdinalIgnoreCase)
                || normalized.Equals("no", StringComparison.OrdinalIgnoreCase);
        }

        private static void PopulateIdentityAndAliveFields(VerificationProviderResult result)
        {
            if (string.IsNullOrWhiteSpace(result.RawJson))
            {
                return;
            }

            try
            {
                using var document = JsonDocument.Parse(result.RawJson);
                var root = document.RootElement;
                var data = root.TryGetProperty("data", out var dataElement) && dataElement.ValueKind == JsonValueKind.Object
                    ? dataElement
                    : root;

                result.IdNoMatchStatus = TryGetString(data, "idnoMatchStatus")
                    ?? TryGetString(root, "idnoMatchStatus")
                    ?? TryFindString(root, "idnoMatchStatus");
                result.FirstNames = TryGetString(data, "firstNames")
                    ?? TryGetString(root, "firstNames")
                    ?? TryFindString(root, "firstNames");
                result.SurName = TryGetString(data, "surName")
                    ?? TryGetString(root, "surName")
                    ?? TryFindString(root, "surName");
                result.Gender = TryGetString(data, "gender")
                    ?? TryGetString(root, "gender")
                    ?? TryFindString(root, "gender");
                result.Citizenship = TryGetString(data, "citizenship")
                    ?? TryGetString(root, "citizenship")
                    ?? TryFindString(root, "citizenship");
                result.IdentityDocumentType = TryGetString(data, "identityDocumentType")
                    ?? TryGetString(root, "identityDocumentType")
                    ?? TryFindString(root, "identityDocumentType");

                var dobText = TryGetString(data, "dob") ?? TryGetString(root, "dob") ?? TryFindString(root, "dob");
                if (!string.IsNullOrWhiteSpace(dobText) && DateTime.TryParse(dobText, out var dob))
                {
                    result.Dob = dob;
                }

                result.IdBlocked = TryGetBoolean(data, "idBlocked")
                    ?? TryGetBoolean(root, "idBlocked")
                    ?? TryFindBoolean(root, "idBlocked");

                var deceasedStatus = TryGetBoolean(data, "deceasedStatus")
                    ?? TryGetBoolean(root, "deceasedStatus")
                    ?? TryFindBoolean(root, "deceasedStatus");
                if (deceasedStatus == null)
                {
                    var deceasedStatusText = TryGetString(data, "deceasedStatus")
                        ?? TryGetString(root, "deceasedStatus")
                        ?? TryFindString(root, "deceasedStatus");
                    if (!string.IsNullOrWhiteSpace(deceasedStatusText))
                    {
                        deceasedStatus = deceasedStatusText.Trim().Equals("deceased", StringComparison.OrdinalIgnoreCase)
                            || deceasedStatusText.Trim().Equals("true", StringComparison.OrdinalIgnoreCase)
                            || deceasedStatusText.Trim().Equals("yes", StringComparison.OrdinalIgnoreCase);
                    }
                }

                result.LifeStatus = deceasedStatus switch
                {
                    true => Enums.LifeStatus.Deceased,
                    false => Enums.LifeStatus.Alive,
                    null => Enums.LifeStatus.Unknown,
                };

                var deceasedDateText = TryGetString(data, "deceasedDate") ?? TryGetString(root, "deceasedDate") ?? TryFindString(root, "deceasedDate");
                if (!string.IsNullOrWhiteSpace(deceasedDateText) && DateTime.TryParse(deceasedDateText, out var deceasedDate))
                {
                    result.DeceasedDate = deceasedDate;
                }

                if (result.IdBlocked == true)
                {
                    result.Success = false;
                    result.Status = "IdBlocked";
                    result.Message = "VerifyNow reports this ID number as blocked by Home Affairs.";
                }
                else if (IsExplicitNoMatch(result.IdNoMatchStatus))
                {
                    result.Success = false;
                    result.Status = "IdentityMismatch";
                    result.Message = string.IsNullOrWhiteSpace(result.Message)
                        ? "VerifyNow could not match the submitted ID number to Home Affairs records."
                        : result.Message;
                }
            }
            catch (JsonException)
            {
                // Leave identity/alive fields unset; base success/status mapping from CreateResult still applies.
            }
        }

        private static string? TryGetString(JsonElement root, string propertyName)
        {
            if (!root.TryGetProperty(propertyName, out var value))
            {
                return null;
            }

            return value.ValueKind == JsonValueKind.String ? value.GetString() : value.ToString();
        }

        private static bool? TryGetBoolean(JsonElement root, string propertyName)
        {
            if (!root.TryGetProperty(propertyName, out var value))
            {
                return null;
            }

            return value.ValueKind switch
            {
                JsonValueKind.True => true,
                JsonValueKind.False => false,
                JsonValueKind.String when bool.TryParse(value.GetString(), out var parsed) => parsed,
                _ => null,
            };
        }

        private static decimal? TryGetDecimal(JsonElement root, string propertyName)
        {
            if (!root.TryGetProperty(propertyName, out var value))
            {
                return null;
            }

            if (value.ValueKind == JsonValueKind.Number && value.TryGetDecimal(out var number))
            {
                return number;
            }

            return value.ValueKind == JsonValueKind.String && decimal.TryParse(value.GetString(), out var parsed)
                ? parsed
                : null;
        }

        private static string? TryFindString(JsonElement root, string propertyName)
        {
            if (root.ValueKind == JsonValueKind.Object)
            {
                foreach (var property in root.EnumerateObject())
                {
                    if (string.Equals(property.Name, propertyName, StringComparison.OrdinalIgnoreCase))
                    {
                        return property.Value.ValueKind == JsonValueKind.String
                            ? property.Value.GetString()
                            : property.Value.ToString();
                    }

                    var nested = TryFindString(property.Value, propertyName);
                    if (!string.IsNullOrWhiteSpace(nested))
                    {
                        return nested;
                    }
                }
            }

            if (root.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in root.EnumerateArray())
                {
                    var nested = TryFindString(item, propertyName);
                    if (!string.IsNullOrWhiteSpace(nested))
                    {
                        return nested;
                    }
                }
            }

            return null;
        }

        private static bool? TryFindBoolean(JsonElement root, string propertyName)
        {
            if (root.ValueKind == JsonValueKind.Object)
            {
                foreach (var property in root.EnumerateObject())
                {
                    if (string.Equals(property.Name, propertyName, StringComparison.OrdinalIgnoreCase))
                    {
                        return property.Value.ValueKind switch
                        {
                            JsonValueKind.True => true,
                            JsonValueKind.False => false,
                            JsonValueKind.String when bool.TryParse(property.Value.GetString(), out var parsed) => parsed,
                            _ => null,
                        };
                    }

                    var nested = TryFindBoolean(property.Value, propertyName);
                    if (nested.HasValue)
                    {
                        return nested;
                    }
                }
            }

            if (root.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in root.EnumerateArray())
                {
                    var nested = TryFindBoolean(item, propertyName);
                    if (nested.HasValue)
                    {
                        return nested;
                    }
                }
            }

            return null;
        }

        private static decimal? TryFindDecimal(JsonElement root, string propertyName)
        {
            if (root.ValueKind == JsonValueKind.Object)
            {
                foreach (var property in root.EnumerateObject())
                {
                    if (string.Equals(property.Name, propertyName, StringComparison.OrdinalIgnoreCase))
                    {
                        if (property.Value.ValueKind == JsonValueKind.Number && property.Value.TryGetDecimal(out var number))
                        {
                            return number;
                        }

                        return property.Value.ValueKind == JsonValueKind.String && decimal.TryParse(property.Value.GetString(), out var parsed)
                            ? parsed
                            : null;
                    }

                    var nested = TryFindDecimal(property.Value, propertyName);
                    if (nested.HasValue)
                    {
                        return nested;
                    }
                }
            }

            if (root.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in root.EnumerateArray())
                {
                    var nested = TryFindDecimal(item, propertyName);
                    if (nested.HasValue)
                    {
                        return nested;
                    }
                }
            }

            return null;
        }

        private async Task<VerificationProviderResult> SendVerifyNowRequestAsync(
            string reportType,
            string idempotencyKey,
            object payload,
            string idNumber,
            CancellationToken cancellationToken)
        {
            return await this.SendVerifyNowRequestAsync(
                VerifyPath,
                reportType,
                idempotencyKey,
                payload,
                idNumber,
                cancellationToken,
                includeReportType: true);
        }

        private async Task<VerificationProviderResult> SendVerifyNowRequestAsync(
            string path,
            string operationName,
            string idempotencyKey,
            object payload,
            string idNumber,
            CancellationToken cancellationToken,
            bool includeReportType)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, path);
            request.Headers.Add("Idempotency-Key", idempotencyKey);
            var apiKey = this.ResolveApiKey();
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                logger.LogWarning(
                    "VerifyNow provider request {ReportType} was not sent because no API key is configured.",
                    operationName);
                return new VerificationProviderResult
                {
                    Success = false,
                    Status = "ApiKeyMissing",
                    HttpStatusCode = 401,
                    Message = "VerifyNow API key is not configured.",
                };
            }

            request.Headers.Add("x-api-key", apiKey);
            request.Content = JsonContent.Create(this.CreatePayload(operationName, payload, includeReportType));

            logger.LogInformation(
                "Provider request {ReportType} sent to VerifyNow for SA ID {MaskedIdNumber}.",
                operationName,
                MaskIdNumber(idNumber));

            try
            {
                using var response = await httpClient.SendAsync(request, cancellationToken);
                var rawJson = await response.Content.ReadAsStringAsync(cancellationToken);
                logger.LogInformation(
                    "Provider response received from VerifyNow with HTTP {StatusCode}.",
                    (int)response.StatusCode);

                return CreateResult(response.StatusCode, rawJson);
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (HttpRequestException exception)
            {
                logger.LogWarning(exception, "Temporary VerifyNow network failure for SA ID {MaskedIdNumber}.", MaskIdNumber(idNumber));
                throw;
            }
        }

        private object CreatePayload(string reportType, object payload, bool includeReportType)
        {
            var json = JsonSerializer.SerializeToElement(payload);
            var values = new Dictionary<string, object?>
            {
                ["mode"] = string.IsNullOrWhiteSpace(this.options.Mode) ? "sandbox" : this.options.Mode,
            };

            if (includeReportType)
            {
                values["reportType"] = reportType;
            }

            foreach (var property in json.EnumerateObject())
            {
                values[property.Name] = property.Value.ValueKind == JsonValueKind.String
                    ? property.Value.GetString()
                    : property.Value.ToString();
            }

            return values;
        }

        private string ResolveApiKey()
        {
            return Environment.GetEnvironmentVariable("VERIFYNOW_API_KEY")
                ?? Environment.GetEnvironmentVariable("Values__VerifyNow__ApiKey")
                ?? this.options.ApiKey;
        }
    }
}
