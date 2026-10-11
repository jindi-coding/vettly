// <copyright file="OnModelCreation.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Data.Context
{
    using Microsoft.EntityFrameworkCore;
    using Vettly.Data.Context.Extension;
    using Vettly.Entities;
    using Vettly.Entities.Account;

    internal static class OnModelCreation
    {
        public static void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OccupationPricingEntity>(entity =>
            {
                entity.Property(e => e.BaseVerificationFee).HasPrecision(18, 2).HasDefaultValue(250m);
                entity.Property(e => e.ActivationFee).HasPrecision(18, 2);
                entity.Property(e => e.ProfileUnlockFee).HasPrecision(18, 2);
                entity.Property(e => e.MonthlySubscriptionFee).HasPrecision(18, 2);
                entity.HasIndex("OccupationId").IsUnique();
            });

            modelBuilder.Entity<ApplicationUserEntity>(entity =>
            {
                entity.HasIndex(e => e.GoogleId)
                    .IsUnique()
                    .HasFilter("[GoogleId] <> ''");
                entity.HasIndex(e => e.AccountStatus);
                entity.HasIndex(e => e.UserType);
                entity.Property(e => e.GoogleId).HasMaxLength(128);
                entity.Property(e => e.SuspendedReason).HasMaxLength(250);
            });

            modelBuilder.Entity<WorkerProfileEntity>(entity =>
            {
                entity.HasIndex(e => e.UserId).IsUnique();
                entity.HasIndex(e => e.FirstName);
                entity.HasIndex(e => e.LastName);
                entity.HasIndex(e => e.WorkerStatus);
                entity.HasIndex(e => e.IsVisible);
                entity.HasIndex(e => e.IsAvailable);
                entity.HasIndex(e => e.YearsExperience);
                entity.HasIndex(e => e.NationalityId);
                entity.HasIndex(e => e.CurrentCountryId);
                entity.HasIndex(e => e.WorkCountryId);
                entity.Property(e => e.FirstName).HasMaxLength(100);
                entity.Property(e => e.LastName).HasMaxLength(100);
                entity.Property(e => e.IdentityNumber).HasMaxLength(50);
                entity.Property(e => e.PassportNumber).HasMaxLength(50);
            });

            modelBuilder.Entity<ProvinceEntity>(entity =>
            {
                entity.HasIndex(e => e.Code).IsUnique();
                entity.HasIndex(e => new { e.CountryId, e.Name });
                entity.Property(e => e.Code).HasMaxLength(10);
                entity.Property(e => e.Name).HasMaxLength(100);
            });

            modelBuilder.Entity<EmployerProfileEntity>(entity =>
            {
                entity.HasIndex(e => e.UserId).IsUnique();
                entity.HasIndex(e => e.LifecycleStatus);
                entity.HasIndex(e => e.SubscriptionTier);
                entity.Property(e => e.IdentityNumber).HasMaxLength(50);
                entity.Property(e => e.PassportNumber).HasMaxLength(50);
                entity.Property(e => e.CompanyName).HasMaxLength(160);
                entity.Property(e => e.RegistrationNumber).HasMaxLength(80);
                entity.Property(e => e.VatNumber).HasMaxLength(80);
                entity.Property(e => e.DirectorFirstName).HasMaxLength(100);
                entity.Property(e => e.DirectorLastName).HasMaxLength(100);
                entity.Property(e => e.DirectorIdentityNumber).HasMaxLength(50);
                entity.Property(e => e.DirectorPassportNumber).HasMaxLength(50);
                entity.Property(e => e.CompanyEmail).HasMaxLength(256);
                entity.Property(e => e.CompanyPhone).HasMaxLength(40);
                entity.Property(e => e.WebsiteUrl).HasMaxLength(250);
                entity.Property(e => e.AddressLine1).HasMaxLength(160);
                entity.Property(e => e.AddressLine2).HasMaxLength(160);
                entity.Property(e => e.City).HasMaxLength(100);
                entity.Property(e => e.Province).HasMaxLength(100);
                entity.Property(e => e.PostalCode).HasMaxLength(20);
                entity.Property(e => e.CompanyDescription).HasMaxLength(1000);
            });

            modelBuilder.Entity<ProfileOccupationEntity>(entity =>
            {
                entity.HasIndex(e => new { e.ProfileId, e.OccupationId }).IsUnique();
                entity.HasIndex(e => e.ProfileId);
                entity.HasIndex(e => e.OccupationId);
                entity.HasIndex(e => e.VerificationStatus);
                entity.HasOne(e => e.Vehicle)
                    .WithMany(e => e.ProfileOccupations)
                    .HasForeignKey(e => e.VehicleId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<VehicleManufacturerEntity>(entity =>
            {
                entity.HasIndex(e => e.Code)
                    .IsUnique()
                    .HasFilter("[Code] <> ''");
                entity.HasIndex(e => e.CountryId);
                entity.Property(e => e.Code).HasMaxLength(80);
                entity.Property(e => e.Name).HasMaxLength(120);
                entity.HasOne(e => e.Country)
                    .WithMany()
                    .HasForeignKey(e => e.CountryId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<VehicleModelEntity>(entity =>
            {
                entity.HasIndex(e => e.VehicleManufacturerId);
                entity.HasIndex(e => new { e.VehicleManufacturerId, e.Code })
                    .IsUnique()
                    .HasFilter("[Code] <> ''");
                entity.Property(e => e.Code).HasMaxLength(80);
                entity.Property(e => e.Name).HasMaxLength(120);
            });

            modelBuilder.Entity<BodyTypeEntity>(entity =>
            {
                entity.HasIndex(e => e.Code)
                    .IsUnique()
                    .HasFilter("[Code] <> ''");
                entity.Property(e => e.Code).HasMaxLength(80);
                entity.Property(e => e.Name).HasMaxLength(120);
            });

            modelBuilder.Entity<VehicleModelBodyTypeEntity>(entity =>
            {
                entity.HasIndex(e => e.VehicleModelId);
                entity.HasIndex(e => e.BodyTypeId);
                entity.HasIndex(e => new { e.VehicleModelId, e.BodyTypeId }).IsUnique();
                entity.HasOne(e => e.VehicleModel)
                    .WithMany(e => e.VehicleModelBodyTypes)
                    .HasForeignKey(e => e.VehicleModelId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.BodyType)
                    .WithMany(e => e.VehicleModelBodyTypes)
                    .HasForeignKey(e => e.BodyTypeId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<VehicleEntity>(entity =>
            {
                entity.HasIndex(e => e.EmployerProfileId);
                entity.HasIndex(e => e.LicensePlate);
                entity.HasIndex(e => new { e.EmployerProfileId, e.LicensePlate })
                    .IsUnique()
                    .HasFilter("[EmployerProfileId] IS NOT NULL AND [IsActive] = 1");
                entity.HasIndex(e => e.UsageType);
                entity.Property(e => e.LicensePlate).HasMaxLength(20);
                entity.Property(e => e.Color).HasMaxLength(50);
                entity.Property(e => e.UsageType).HasMaxLength(50);
                entity.Property(e => e.EHailingPlatform).HasMaxLength(50);
                entity.Property(e => e.RentalAmount).HasPrecision(18, 2);
                entity.Property(e => e.TruckType).HasMaxLength(50);
                entity.Property(e => e.LoadCapacity).HasMaxLength(50);
                entity.Property(e => e.RequiredLicenseCode).HasMaxLength(20);
                entity.HasOne(e => e.EmployerProfile)
                    .WithMany()
                    .HasForeignKey(e => e.EmployerProfileId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<ProfileDocumentEntity>(entity =>
            {
                entity.HasIndex(e => new { e.ProfileId, e.DocumentType });
                entity.HasIndex(e => e.ProfileId);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.SubmittedAt);
                entity.HasIndex(e => e.ExpiresAt);
                entity.Property(e => e.ReviewedByAdminId).HasMaxLength(450);
                entity.Property(e => e.RejectionReason).HasMaxLength(500);
            });

            modelBuilder.Entity<VerificationEntity>(entity =>
            {
                entity.HasIndex(e => new { e.ProfileOccupationId, e.Type });
                entity.HasIndex(e => e.Status);
                entity.Property(e => e.ReviewedByAdminId).HasMaxLength(450);
                entity.Property(e => e.RejectionReason).HasMaxLength(500);
                entity.Property(e => e.Notes).HasMaxLength(1000);
            });

            modelBuilder.Entity<VerificationRequestEntity>(entity =>
            {
                entity.HasIndex(e => new { e.SubjectType, e.SubjectId });
                entity.HasIndex(e => new { e.SubjectType, e.SubjectId, e.VerificationType, e.Status });
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.ProviderReferenceId);
                entity.HasIndex(e => e.ProviderRequestId);
                entity.HasIndex(e => e.IdempotencyKey)
                    .IsUnique()
                    .HasFilter("[IdempotencyKey] <> ''");
                entity.HasIndex(e => e.ProviderTransactionId);
                entity.HasIndex(e => new { e.SubjectType, e.SubjectId, e.CheckType, e.NormalizedIdentityHash, e.Status, e.ExpiresAt });
                entity.HasIndex(e => new { e.SubjectType, e.SubjectId, e.CheckType, e.NormalizedIdentityHash, e.BiometricReferenceHash, e.Status })
                    .IsUnique()
                    .HasFilter("[Status] IN (0, 6, 7)");
                entity.HasIndex(e => e.CheckType);
                entity.HasIndex(e => e.NormalizedIdentityHash);
                entity.HasIndex(e => e.BiometricReferenceHash);
                entity.Property(e => e.ProviderReferenceId).HasMaxLength(160);
                entity.Property(e => e.ProviderReportType).HasMaxLength(120);
                entity.Property(e => e.ProviderMode).HasMaxLength(40);
                entity.Property(e => e.IdempotencyKey).HasMaxLength(120).IsRequired();
                entity.Property(e => e.NormalizedIdentityHash).HasMaxLength(128);
                entity.Property(e => e.BiometricReferenceHash).HasMaxLength(128);
                entity.Property(e => e.IdentityLast4).HasMaxLength(4);
                entity.Property(e => e.ProviderStatus).HasMaxLength(120);
                entity.Property(e => e.ProviderRequestId).HasMaxLength(160);
                entity.Property(e => e.ProviderTransactionId).HasMaxLength(160);
                entity.Property(e => e.RequestJson).HasColumnType("nvarchar(max)");
                entity.Property(e => e.ResponseJson).HasColumnType("nvarchar(max)");
                entity.Property(e => e.ConfidenceScore).HasPrecision(5, 2);
                entity.Property(e => e.ProviderRemainingCredits).HasPrecision(18, 2);
                entity.Property(e => e.SummaryResult).HasMaxLength(1000);
                entity.Property(e => e.FailureReason).HasMaxLength(500);
            });

            modelBuilder.Entity<VerificationCheckEntity>(entity =>
            {
                entity.HasIndex(e => e.VerificationRequestId);
                entity.HasIndex(e => new { e.VerificationRequestId, e.VerificationType });
                entity.HasIndex(e => e.ProviderReferenceId);
                entity.Property(e => e.ProviderReferenceId).HasMaxLength(160);
                entity.Property(e => e.SummaryResult).HasMaxLength(1000);
                entity.Property(e => e.FailureReason).HasMaxLength(500);
                entity.HasOne(e => e.VerificationRequest)
                    .WithMany(e => e.Checks)
                    .HasForeignKey(e => e.VerificationRequestId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<VerificationConsentEntity>(entity =>
            {
                entity.HasIndex(e => new { e.SubjectType, e.SubjectId, e.VerificationType });
                entity.HasIndex(e => e.ConsentReference).IsUnique();
                entity.Property(e => e.ConsentType).HasMaxLength(100);
                entity.Property(e => e.UserIp).HasMaxLength(80);
                entity.Property(e => e.UserAgent).HasMaxLength(500);
                entity.Property(e => e.TermsVersion).HasMaxLength(80);
                entity.Property(e => e.ConsentReference).HasMaxLength(120);
                entity.HasOne(e => e.VerificationRequest)
                    .WithMany(e => e.Consents)
                    .HasForeignKey(e => e.VerificationRequestId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<VerificationAuditLogEntity>(entity =>
            {
                entity.HasIndex(e => e.VerificationRequestId);
                entity.HasIndex(e => new { e.SubjectType, e.SubjectId });
                entity.HasIndex(e => e.OccurredAt);
                entity.Property(e => e.Action).HasMaxLength(120);
                entity.Property(e => e.ActorUserId).HasMaxLength(450);
                entity.Property(e => e.Notes).HasMaxLength(1000);
                entity.HasOne(e => e.VerificationRequest)
                    .WithMany(e => e.AuditLogs)
                    .HasForeignKey(e => e.VerificationRequestId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<VerificationProviderLogEntity>(entity =>
            {
                entity.HasIndex(e => e.VerificationRequestId);
                entity.HasIndex(e => e.ProviderReferenceId);
                entity.Property(e => e.ProviderReferenceId).HasMaxLength(160);
                entity.Property(e => e.ProviderRequestId).HasMaxLength(160);
                entity.Property(e => e.ProviderTransactionId).HasMaxLength(160);
                entity.Property(e => e.Operation).HasMaxLength(120);
                entity.Property(e => e.RemainingCredits).HasPrecision(18, 2);
                entity.Property(e => e.Summary).HasMaxLength(1000);
                entity.Property(e => e.FailureReason).HasMaxLength(500);
                entity.Property(e => e.ActorUserId).HasMaxLength(450);
                entity.HasOne(e => e.VerificationRequest)
                    .WithMany()
                    .HasForeignKey(e => e.VerificationRequestId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<VerificationCheckConfigurationEntity>(entity =>
            {
                entity.HasIndex(e => new { e.SubjectType, e.CheckType }).IsUnique();
                entity.HasIndex(e => new { e.SubjectType, e.IsEnabled, e.DisplayOrder });
                entity.Property(e => e.ProviderReportType).HasMaxLength(120);
                entity.Property(e => e.DisplayLabel).HasMaxLength(160);
            });

            modelBuilder.Entity<VerificationDisclosureEntity>(entity =>
            {
                entity.HasIndex(e => e.WorkerProfileId);
                entity.HasIndex(e => e.EmployerUserId);
                entity.HasIndex(e => e.DisclosedAt);
                entity.HasIndex(e => e.ExpiresAt);
                entity.Property(e => e.EmployerUserId).HasMaxLength(450);
                entity.Property(e => e.DisclosureType).HasMaxLength(120);
                entity.Property(e => e.Purpose).HasMaxLength(500);
                entity.Property(e => e.DisclosedByUserId).HasMaxLength(450);
            });

            modelBuilder.Entity<SensitiveDataAccessLogEntity>(entity =>
            {
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.TargetUserId);
                entity.HasIndex(e => e.WorkerProfileId);
                entity.HasIndex(e => e.CreatedDate);
                entity.HasIndex(e => e.WasAllowed);
                entity.Property(e => e.UserId).HasMaxLength(450);
                entity.Property(e => e.TargetUserId).HasMaxLength(450);
                entity.Property(e => e.EntityType).HasMaxLength(120);
                entity.Property(e => e.EntityId).HasMaxLength(120);
                entity.Property(e => e.AccessType).HasMaxLength(120);
                entity.Property(e => e.Purpose).HasMaxLength(500);
                entity.Property(e => e.IpAddress).HasMaxLength(80);
                entity.Property(e => e.UserAgent).HasMaxLength(500);
                entity.Property(e => e.DenialReason).HasMaxLength(500);
            });

            modelBuilder.Entity<ManualVerificationReviewEntity>(entity =>
            {
                entity.HasIndex(e => e.VerificationRequestId);
                entity.HasIndex(e => e.ReviewerUserId);
                entity.Property(e => e.ReviewerUserId).HasMaxLength(450);
                entity.Property(e => e.Notes).HasMaxLength(1000);
                entity.Property(e => e.RejectionReason).HasMaxLength(500);
                entity.HasOne(e => e.VerificationRequest)
                    .WithMany()
                    .HasForeignKey(e => e.VerificationRequestId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<VerificationDocumentEntity>(entity =>
            {
                entity.HasIndex(e => e.VerificationRequestId);
                entity.HasIndex(e => e.AttachmentId);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => new { e.VerificationRequestId, e.VerificationType });
                entity.Property(e => e.ReviewedByAdminId).HasMaxLength(450);
                entity.Property(e => e.Notes).HasMaxLength(1000);
                entity.Property(e => e.RejectionReason).HasMaxLength(500);
                entity.HasOne(e => e.VerificationRequest)
                    .WithMany()
                    .HasForeignKey(e => e.VerificationRequestId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.Attachment)
                    .WithMany()
                    .HasForeignKey(e => e.AttachmentId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<VerificationHistoryEntity>(entity =>
            {
                entity.HasIndex(e => e.VerificationId);
                entity.HasIndex(e => e.ProfileDocumentId);
                entity.HasIndex(e => e.ReviewedAt);
                entity.Property(e => e.ReviewerId).HasMaxLength(450);
                entity.Property(e => e.RejectionReason).HasMaxLength(500);
                entity.Property(e => e.Notes).HasMaxLength(1000);
            });

            modelBuilder.Entity<DocumentReviewEntity>(entity =>
            {
                entity.HasIndex(e => new { e.ProfileDocumentId, e.ReviewedAt });
                entity.HasIndex(e => e.ReviewerId);
                entity.Property(e => e.ReviewerId).HasMaxLength(450);
                entity.Property(e => e.RejectionReason).HasMaxLength(500);
                entity.Property(e => e.Notes).HasMaxLength(1000);
            });

            modelBuilder.Entity<AttachmentsEntity>(entity =>
            {
                entity.HasIndex(e => e.Type);
                entity.Property(e => e.FileName).HasMaxLength(255);
                entity.Property(e => e.Type).HasMaxLength(100);
            });

            modelBuilder.Entity<AddressEntity>(entity =>
            {
                entity.HasIndex(e => new { e.ProfileId, e.AddressType }).IsUnique();
                entity.HasIndex(e => new { e.Province, e.City });
                entity.Property(e => e.Location).HasMaxLength(250);
                entity.Property(e => e.City).HasMaxLength(100);
                entity.Property(e => e.Province).HasMaxLength(100);
            });

            modelBuilder.Entity<DemandScoreEntity>(entity =>
            {
                entity.HasIndex(e => e.FinalScore);
                entity.HasIndex(e => new { e.ProfileOccupationId, e.IsCurrent });
                entity.HasIndex(e => new { e.IsCurrent, e.FinalScore });
                entity.HasIndex(e => new { e.ProfileOccupationId, e.FinalScore });
                entity.HasIndex(e => e.LastCalculated);
                entity.Property(e => e.CalculationVersion).HasMaxLength(40);
                entity.Property(e => e.RuleBreakdownJson).HasColumnType("nvarchar(max)");
            });

            modelBuilder.Entity<DemandScoreHistoryEntity>(entity =>
            {
                entity.HasIndex(e => e.DemandScoreId);
                entity.HasIndex(e => e.ProfileId);
                entity.HasIndex(e => e.ProfileOccupationId);
                entity.HasIndex(e => e.CalculatedAt);
                entity.HasIndex(e => new { e.ProfileOccupationId, e.CalculatedAt });
                entity.HasIndex(e => e.FinalScore);
                entity.Property(e => e.CalculationVersion).HasMaxLength(40);
                entity.Property(e => e.Reason).HasMaxLength(250);
                entity.Property(e => e.CalculatedBy).HasMaxLength(450);
                entity.Property(e => e.RuleBreakdownJson).HasColumnType("nvarchar(max)");
            });

            modelBuilder.Entity<ProfileViewEntity>(entity =>
            {
                entity.HasIndex(e => new { e.ProfileId, e.ViewedAt });
                entity.HasIndex(e => e.ViewerUserId);
            });

            modelBuilder.Entity<SubscriptionEntity>(entity =>
            {
                entity.HasIndex(e => new { e.UserId, e.Status });
                entity.HasIndex(e => e.SubscriptionPlanId);
                entity.HasIndex(e => e.EndDate);
            });

            modelBuilder.Entity<SubscriptionPlanEntity>(entity =>
            {
                entity.HasIndex(e => e.Code)
                    .IsUnique()
                    .HasFilter("[Code] <> ''");
                entity.HasIndex(e => e.IsActive);
                entity.HasIndex(e => e.DisplayOrder);
                entity.Property(e => e.Code).HasMaxLength(80);
                entity.Property(e => e.Name).HasMaxLength(120);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.Currency).HasMaxLength(3);
                entity.Property(e => e.BillingInterval).HasMaxLength(40);
                entity.Property(e => e.Features).HasMaxLength(1000);
                entity.Property(e => e.Amount).HasPrecision(18, 2);
            });

            modelBuilder.Entity<ProfileUnlockEntity>(entity =>
            {
                entity.HasIndex(e => new { e.ProfileId, e.ExpiresAt });
                entity.HasIndex(e => new { e.CreatedUser, e.ProfileId, e.IsActive });
            });

            modelBuilder.Entity<PaymentEntity>(entity =>
            {
                entity.HasIndex(e => e.PaymentReference).IsUnique();
                entity.HasIndex(e => new { e.Provider, e.ProviderReference })
                    .IsUnique()
                    .HasFilter("[ProviderReference] <> ''");
                entity.HasIndex(e => e.IdempotencyKey);
                entity.HasIndex(e => e.ProviderTransactionId);
                entity.HasIndex(e => e.ProviderReference);
                entity.HasIndex(e => e.OccupationPricingId);
                entity.HasIndex(e => e.WorkerProfileId);
                entity.HasIndex(e => e.EmployerSubscriptionId);
                entity.HasIndex(e => e.WorkerAccessId);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.PaymentType);
                entity.HasIndex(e => e.CreatedDate);
                entity.HasIndex(e => new { e.CreatedUser, e.WorkerProfileId, e.PaymentType, e.Status });
                entity.HasIndex(e => new { e.WorkerProfileId, e.Status });
                entity.HasIndex(e => e.NextRetryAt);
                entity.Property(e => e.PaymentReference).HasMaxLength(80);
                entity.Property(e => e.IdempotencyKey).HasMaxLength(120);
                entity.Property(e => e.Provider).HasMaxLength(80);
                entity.Property(e => e.ProviderReference).HasMaxLength(160);
                entity.Property(e => e.ProviderTransactionId).HasMaxLength(160);
                entity.Property(e => e.PaymentUrl).HasMaxLength(1000);
                entity.Property(e => e.Currency).HasMaxLength(3);
                entity.Property(e => e.ProviderStatus).HasMaxLength(80);
                entity.Property(e => e.LastWebhookEventId).HasMaxLength(160);
                entity.Property(e => e.FailureReason).HasMaxLength(500);
                entity.HasOne(e => e.EmployerSubscription)
                    .WithMany(s => s.Payments)
                    .HasForeignKey(e => e.EmployerSubscriptionId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.WorkerAccess)
                    .WithMany(w => w.Payments)
                    .HasForeignKey(e => e.WorkerAccessId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.BillingPlan)
                    .WithMany()
                    .HasForeignKey(e => e.BillingPlanId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(e => e.BillingPlanId);
            });

            modelBuilder.Entity<PaymentAuditEntity>(entity =>
            {
                entity.HasIndex(e => new { e.PaymentId, e.OccurredAt });
                entity.Property(e => e.Provider).HasMaxLength(80);
                entity.Property(e => e.ProviderReference).HasMaxLength(160);
                entity.Property(e => e.ProviderTransactionId).HasMaxLength(160);
                entity.Property(e => e.EventType).HasMaxLength(100);
                entity.Property(e => e.Notes).HasMaxLength(1000);
            });

            modelBuilder.Entity<PaymentWebhookEventEntity>(entity =>
            {
                entity.HasIndex(e => new { e.Provider, e.EventId }).IsUnique();
                entity.HasIndex(e => e.PaymentReference);
                entity.HasIndex(e => e.PayloadHash);
                entity.Property(e => e.Provider).HasMaxLength(80);
                entity.Property(e => e.EventId).HasMaxLength(160);
                entity.Property(e => e.PaymentReference).HasMaxLength(80);
                entity.Property(e => e.ProviderReference).HasMaxLength(160);
                entity.Property(e => e.PayloadHash).HasMaxLength(128);
                entity.Property(e => e.Signature).HasMaxLength(500);
            });

            modelBuilder.Entity<AdminAccessEntity>(entity =>
            {
                entity.HasIndex(e => e.NormalizedEmail).IsUnique();
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.Status);
                entity.Property(e => e.Email).HasMaxLength(256);
                entity.Property(e => e.NormalizedEmail).HasMaxLength(256);
                entity.Property(e => e.UserId).HasMaxLength(450);
                entity.Property(e => e.InvitedByAdminId).HasMaxLength(450);
                entity.Property(e => e.RevokedByAdminId).HasMaxLength(450);
                entity.Property(e => e.RevocationReason).HasMaxLength(500);
            });

            modelBuilder.Entity<AdminAuditLogEntity>(entity =>
            {
                entity.HasIndex(e => e.AdminUserId);
                entity.HasIndex(e => new { e.TargetType, e.TargetId });
                entity.HasIndex(e => e.CreatedDate);
                entity.Property(e => e.AdminUserId).HasMaxLength(450);
                entity.Property(e => e.Action).HasMaxLength(120);
                entity.Property(e => e.TargetType).HasMaxLength(120);
                entity.Property(e => e.TargetId).HasMaxLength(120);
                entity.Property(e => e.Notes).HasMaxLength(1000);
            });

            modelBuilder.Entity<HireRequestEntity>(entity =>
            {
                entity.HasIndex(e => new { e.EmployerProfileId, e.Status });
                entity.HasIndex(e => new { e.WorkerProfileId, e.Status });
                entity.HasIndex(e => e.ExpiresAt);
                entity.HasIndex(e => new { e.WorkerProfileId, e.EmployerProfileId, e.Status });
                entity.HasIndex(e => e.CreatedDate);
                entity.Property(e => e.BudgetRate).HasPrecision(18, 2);
                entity.Property(e => e.Role).HasMaxLength(120);
                entity.Property(e => e.Duration).HasMaxLength(120);
                entity.Property(e => e.WorkLocation).HasMaxLength(200);
                entity.Property(e => e.Message).HasMaxLength(1000);
                entity.Property(e => e.RejectionReason).HasMaxLength(500);
                entity.Property(e => e.CancelReason).HasMaxLength(500);
                entity.HasIndex(e => e.EmployerVehicleId);
                entity.HasOne(e => e.EmployerProfile).WithMany().HasForeignKey(e => e.EmployerProfileId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.WorkerProfile).WithMany().HasForeignKey(e => e.WorkerProfileId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.ProfileOccupation).WithMany().HasForeignKey(e => e.ProfileOccupationId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.ProfileUnlock).WithMany().HasForeignKey(e => e.ProfileUnlockId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.EmployerVehicle).WithMany().HasForeignKey(e => e.EmployerVehicleId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.BudgetType).WithMany().HasForeignKey(e => e.BudgetTypeId).OnDelete(DeleteBehavior.Restrict);
                entity.Property(e => e.BudgetTypeName).HasMaxLength(80);
            });

            modelBuilder.Entity<HireContractEntity>(entity =>
            {
                entity.HasIndex(e => e.HireRequestId).IsUnique();
                entity.HasIndex(e => new { e.EmployerProfileId, e.Status });
                entity.HasIndex(e => new { e.WorkerProfileId, e.Status });
                entity.Property(e => e.TermsSummary).HasMaxLength(1000);
                entity.HasOne(e => e.HireRequest).WithOne(e => e.Contract).HasForeignKey<HireContractEntity>(e => e.HireRequestId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.EmployerProfile).WithMany().HasForeignKey(e => e.EmployerProfileId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.WorkerProfile).WithMany().HasForeignKey(e => e.WorkerProfileId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<HireStatusHistoryEntity>(entity =>
            {
                entity.HasIndex(e => new { e.HireRequestId, e.ChangedAt });
                entity.HasIndex(e => e.ActorUserId);
                entity.Property(e => e.ActorUserId).HasMaxLength(450);
                entity.Property(e => e.ActorRole).HasMaxLength(80);
                entity.Property(e => e.Reason).HasMaxLength(500);
                entity.Property(e => e.Notes).HasMaxLength(1000);
            });

            modelBuilder.Entity<HireRequestDraftEntity>(entity =>
            {
                entity.HasIndex(e => new { e.EmployerProfileId, e.WorkerProfileId });
                entity.HasIndex(e => e.ExpiresAt);
                entity.Property(e => e.OccupationSlug).HasMaxLength(120);
                entity.Property(e => e.CurrentStep).HasMaxLength(80);
                entity.Property(e => e.DraftJson).HasColumnType("nvarchar(max)");
                entity.HasOne(e => e.EmployerProfile).WithMany().HasForeignKey(e => e.EmployerProfileId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.WorkerProfile).WithMany().HasForeignKey(e => e.WorkerProfileId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.ProfileOccupation).WithMany().HasForeignKey(e => e.ProfileOccupationId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<HireOccupationRequirementsEntity>(entity =>
            {
                entity.HasIndex(e => e.HireRequestId).IsUnique();
                entity.Property(e => e.OccupationSlug).HasMaxLength(120);
                entity.Property(e => e.RequirementsJson).HasColumnType("nvarchar(max)");
                entity.HasOne(e => e.HireRequest)
                    .WithOne(e => e.OccupationRequirements)
                    .HasForeignKey<HireOccupationRequirementsEntity>(e => e.HireRequestId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<NotificationEntity>(entity =>
            {
                entity.HasIndex(e => new { e.UserId, e.IsRead });
                entity.HasIndex(e => new { e.RelatedEntityId, e.Type });
            });

            modelBuilder.Entity<RefreshTokenEntity>(entity =>
            {
                entity.HasIndex(e => e.TokenHash).IsUnique();
                entity.HasIndex(e => new { e.UserId, e.JwtId });
                entity.HasIndex(e => e.ExpiresAt);
                entity.Property(e => e.TokenHash).HasMaxLength(128);
                entity.Property(e => e.JwtId).HasMaxLength(64);
                entity.Property(e => e.CreatedByIp).HasMaxLength(64);
                entity.Property(e => e.RevokedByIp).HasMaxLength(64);
                entity.Property(e => e.ReplacedByTokenHash).HasMaxLength(128);
                entity.Property(e => e.RevocationReason).HasMaxLength(250);
            });

            // Sprint 7 — Ratings & Reputation
            modelBuilder.Entity<RatingEntity>(entity =>
            {
                entity.HasIndex(e => e.HireRequestId);
                entity.HasIndex(e => e.ReviewerUserId);
                entity.HasIndex(e => e.RevieweeUserId);
                entity.HasIndex(e => e.Direction);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => new { e.HireRequestId, e.ReviewerUserId, e.Direction });
                entity.HasIndex(e => new { e.ReviewerUserId, e.ReviewCycleId, e.Direction }).IsUnique()
                    .HasFilter("[ReviewCycleId] IS NOT NULL");
                entity.Property(e => e.ReviewerUserId).HasMaxLength(450);
                entity.Property(e => e.RevieweeUserId).HasMaxLength(450);
                entity.Property(e => e.OverallScore).HasPrecision(3, 2);
                entity.HasOne(e => e.HireRequest).WithMany().HasForeignKey(e => e.HireRequestId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.ReviewCycle).WithMany(e => e.Ratings).HasForeignKey(e => e.ReviewCycleId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<ReviewEntity>(entity =>
            {
                entity.HasIndex(e => e.RatingId).IsUnique();
                entity.HasIndex(e => e.Visibility);
                entity.HasIndex(e => e.ModerationStatus);
                entity.Property(e => e.Title).HasMaxLength(200);
                entity.Property(e => e.Comment).HasMaxLength(2000);
                entity.HasOne(e => e.Rating).WithOne(e => e.Review).HasForeignKey<ReviewEntity>(e => e.RatingId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<RatingCriteriaScoreEntity>(entity =>
            {
                entity.HasIndex(e => e.RatingId);
                entity.HasIndex(e => new { e.RatingId, e.CriteriaCode });
                entity.Property(e => e.CriteriaCode).HasMaxLength(80);
                entity.Property(e => e.CriteriaName).HasMaxLength(120);
                entity.Property(e => e.Score).HasPrecision(3, 2);
                entity.Property(e => e.Weight).HasPrecision(5, 4);
                entity.HasOne(e => e.Rating).WithMany(e => e.CriteriaScores).HasForeignKey(e => e.RatingId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<ReputationProfileEntity>(entity =>
            {
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => new { e.UserId, e.ProfileType }).IsUnique();
                entity.HasIndex(e => e.ProfileType);
                entity.Property(e => e.UserId).HasMaxLength(450);
                entity.Property(e => e.AverageRating).HasPrecision(3, 2);
                entity.Property(e => e.TrustScore).HasPrecision(5, 2);
                entity.Property(e => e.ReliabilityScore).HasPrecision(5, 2);
                entity.Property(e => e.CommunicationScore).HasPrecision(5, 2);
                entity.Property(e => e.ProfessionalismScore).HasPrecision(5, 2);
                entity.Property(e => e.PaymentReliabilityScore).HasPrecision(5, 2);
                entity.Property(e => e.CompletionScore).HasPrecision(5, 2);
            });

            modelBuilder.Entity<ReputationSnapshotEntity>(entity =>
            {
                entity.HasIndex(e => new { e.ReputationProfileId, e.SnapshotDate });
                entity.Property(e => e.AverageRating).HasPrecision(3, 2);
                entity.Property(e => e.TrustScore).HasPrecision(5, 2);
                entity.Property(e => e.ReliabilityScore).HasPrecision(5, 2);
                entity.Property(e => e.CommunicationScore).HasPrecision(5, 2);
                entity.Property(e => e.PaymentReliabilityScore).HasPrecision(5, 2);
                entity.Property(e => e.CalculationMetadataJson).HasColumnType("nvarchar(max)");
                entity.HasOne(e => e.ReputationProfile).WithMany(e => e.Snapshots).HasForeignKey(e => e.ReputationProfileId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<ReviewDisputeEntity>(entity =>
            {
                entity.HasIndex(e => e.RatingId);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.RaisedByUserId);
                entity.Property(e => e.RaisedByUserId).HasMaxLength(450);
                entity.Property(e => e.AdminReviewerId).HasMaxLength(450);
                entity.Property(e => e.Reason).HasMaxLength(200);
                entity.Property(e => e.Description).HasMaxLength(2000);
                entity.Property(e => e.AdminDecision).HasMaxLength(200);
                entity.Property(e => e.AdminNotes).HasMaxLength(2000);
                entity.HasOne(e => e.Rating).WithMany(e => e.Disputes).HasForeignKey(e => e.RatingId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<EngagementReviewCycleEntity>(entity =>
            {
                entity.HasIndex(e => e.HireRequestId);
                entity.HasIndex(e => new { e.HireRequestId, e.CycleNumber }).IsUnique();
                entity.HasIndex(e => e.Status);
                entity.HasOne(e => e.HireRequest).WithMany().HasForeignKey(e => e.HireRequestId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<EmployerTrustScoreEntity>(entity =>
            {
                entity.HasIndex(e => e.EmployerProfileId).IsUnique();
                entity.HasIndex(e => e.FinalEmployerTrustScore);
                entity.Property(e => e.AverageRatingScore).HasPrecision(5, 2);
                entity.Property(e => e.PaymentReliabilityScore).HasPrecision(5, 2);
                entity.Property(e => e.CommunicationScore).HasPrecision(5, 2);
                entity.Property(e => e.WorkConditionsScore).HasPrecision(5, 2);
                entity.Property(e => e.RespectProfessionalismScore).HasPrecision(5, 2);
                entity.Property(e => e.WouldWorkAgainScore).HasPrecision(5, 2);
                entity.Property(e => e.CompletedEngagementScore).HasPrecision(5, 2);
                entity.Property(e => e.DisputePenaltyScore).HasPrecision(5, 2);
                entity.Property(e => e.FinalEmployerTrustScore).HasPrecision(5, 2);
                entity.HasOne(e => e.EmployerProfile).WithMany().HasForeignKey(e => e.EmployerProfileId).OnDelete(DeleteBehavior.Restrict);
            });

            // Phase 11 — Vehicle & Employer Documents
            modelBuilder.Entity<VehicleDocumentEntity>(entity =>
            {
                entity.HasIndex(e => e.VehicleId);
                entity.HasIndex(e => e.AttachmentId);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.UploadedAt);
                entity.HasIndex(e => new { e.VehicleId, e.DocumentType });
                entity.HasOne(e => e.Vehicle)
                    .WithMany(e => e.Documents)
                    .HasForeignKey(e => e.VehicleId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.Attachment)
                    .WithMany()
                    .HasForeignKey(e => e.AttachmentId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.Property(e => e.ReviewedByAdminId).HasMaxLength(450);
                entity.Property(e => e.RejectionReason).HasMaxLength(500);
            });

            modelBuilder.Entity<EmployerDocumentEntity>(entity =>
            {
                entity.HasIndex(e => e.EmployerProfileId);
                entity.HasIndex(e => e.AttachmentId);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.UploadedAt);
                entity.HasIndex(e => new { e.EmployerProfileId, e.DocumentType });
                entity.HasOne(e => e.EmployerProfile)
                    .WithMany()
                    .HasForeignKey(e => e.EmployerProfileId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.Attachment)
                    .WithMany()
                    .HasForeignKey(e => e.AttachmentId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.Property(e => e.ReviewedByAdminId).HasMaxLength(450);
                entity.Property(e => e.RejectionReason).HasMaxLength(500);
            });

            // Phase 13 — Occupation Requirements & Certification Types
            modelBuilder.Entity<OccupationVerificationRequirementEntity>(entity =>
            {
                entity.HasIndex(e => e.OccupationCategoryId);
                entity.HasIndex(e => e.OccupationId);
                entity.Property(e => e.RequirementCode).HasMaxLength(100).IsRequired();
                entity.Property(e => e.RequirementName).HasMaxLength(200).IsRequired();
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.HasOne(e => e.OccupationCategory)
                    .WithMany()
                    .HasForeignKey(e => e.OccupationCategoryId)
                    .OnDelete(DeleteBehavior.ClientSetNull);
                entity.HasOne(e => e.Occupation)
                    .WithMany()
                    .HasForeignKey(e => e.OccupationId)
                    .OnDelete(DeleteBehavior.ClientSetNull);
            });

            modelBuilder.Entity<CertificationTypeEntity>(entity =>
            {
                entity.HasIndex(e => e.Code).IsUnique();
                entity.HasIndex(e => e.OccupationCategoryId);
                entity.HasIndex(e => e.OccupationId);
                entity.Property(e => e.Code).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.AcceptedFileTypes).HasMaxLength(500);
                entity.HasOne(e => e.OccupationCategory)
                    .WithMany()
                    .HasForeignKey(e => e.OccupationCategoryId)
                    .OnDelete(DeleteBehavior.ClientSetNull);
                entity.HasOne(e => e.Occupation)
                    .WithMany()
                    .HasForeignKey(e => e.OccupationId)
                    .OnDelete(DeleteBehavior.ClientSetNull);
            });

            modelBuilder.Entity<CertificationVerificationEntity>(entity =>
            {
                entity.HasIndex(e => e.WorkerCertificationId);
                entity.Property(e => e.ReviewNotes).HasMaxLength(1000);
                entity.Property(e => e.ReviewedByAdminUserId).HasMaxLength(450);
                entity.HasOne(e => e.WorkerCertification)
                    .WithMany()
                    .HasForeignKey(e => e.WorkerCertificationId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            VehicleManufacturerSeeder.Seed(modelBuilder);
            OccupationCategorySeeder.Seed(modelBuilder);
            OccupationSeeder.Seed(modelBuilder);
            VehicleModelSeeder.Seed(modelBuilder);
            BodyTypeSeeder.Seed(modelBuilder);
            VehicleModelBodyTypeSeeder.Seed(modelBuilder);
            SubscriptionPlanSeeder.Seed(modelBuilder);
            BillingPlanSeeder.Seed(modelBuilder);
            CountrySeeder.Seed(modelBuilder);
            ProvinceSeeder.Seed(modelBuilder);
            BudgetTypeLookupSeeder.Seed(modelBuilder);

            modelBuilder.Entity<BudgetTypeLookupEntity>(entity =>
            {
                entity.HasIndex(e => e.Slug).IsUnique();
                entity.HasIndex(e => e.SortOrder);
                entity.Property(e => e.Name).HasMaxLength(80);
                entity.Property(e => e.Slug).HasMaxLength(80);
            });

            modelBuilder.Entity<BillingPlanEntity>(entity =>
            {
                entity.HasIndex(e => e.Code).IsUnique().HasFilter("[Code] <> ''");
                entity.HasIndex(e => e.IsActive);
                entity.HasIndex(e => e.DisplayOrder);
                entity.HasIndex(e => e.PlanType);
                entity.Property(e => e.Code).HasMaxLength(80);
                entity.Property(e => e.Name).HasMaxLength(120);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.Currency).HasMaxLength(3);
                entity.Property(e => e.Metadata).HasMaxLength(1000);
                entity.Property(e => e.Price).HasPrecision(18, 2);
            });

            modelBuilder.Entity<EmployerSubscriptionEntity>(entity =>
            {
                entity.HasIndex(e => new { e.EmployerProfileId, e.Status });
                entity.HasIndex(e => e.BillingPlanId);
                entity.HasIndex(e => e.ExpiryDate);
                entity.HasIndex(e => new { e.EmployerProfileId, e.IsActive });
                entity.HasOne(e => e.EmployerProfile)
                    .WithMany(p => p.EmployerSubscriptions)
                    .HasForeignKey(e => e.EmployerProfileId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.BillingPlan)
                    .WithMany(p => p.EmployerSubscriptions)
                    .HasForeignKey(e => e.BillingPlanId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<WorkerAccessEntity>(entity =>
            {
                entity.HasIndex(e => new { e.WorkerProfileId, e.Status });
                entity.HasIndex(e => e.BillingPlanId);
                entity.HasIndex(e => e.AccessExpiryDate);
                entity.HasIndex(e => new { e.WorkerProfileId, e.IsActive });
                entity.HasOne(e => e.WorkerProfile)
                    .WithMany()
                    .HasForeignKey(e => e.WorkerProfileId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.BillingPlan)
                    .WithMany(p => p.WorkerAccesses)
                    .HasForeignKey(e => e.BillingPlanId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<ProfileUnlockCreditEntity>(entity =>
            {
                entity.HasIndex(e => e.EmployerProfileId);
                entity.HasIndex(e => e.BillingPlanId);
                entity.HasIndex(e => e.ExpiryDate);
                entity.HasIndex(e => new { e.EmployerProfileId, e.IsActive });
                entity.HasIndex(e => e.EmployerSubscriptionId);
                entity.HasOne(e => e.EmployerProfile)
                    .WithMany()
                    .HasForeignKey(e => e.EmployerProfileId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.BillingPlan)
                    .WithMany()
                    .HasForeignKey(e => e.BillingPlanId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.EmployerSubscription)
                    .WithMany(s => s.UnlockCredits)
                    .HasForeignKey(e => e.EmployerSubscriptionId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<ProfileUnlockTransactionEntity>(entity =>
            {
                entity.HasIndex(e => e.ProfileUnlockCreditId);
                entity.HasIndex(e => e.WorkerProfileId);
                entity.HasIndex(e => new { e.EmployerProfileId, e.WorkerProfileId });
                entity.HasIndex(e => e.ConsumedAt);
                entity.HasOne(e => e.ProfileUnlockCredit)
                    .WithMany(c => c.Transactions)
                    .HasForeignKey(e => e.ProfileUnlockCreditId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.EmployerProfile)
                    .WithMany()
                    .HasForeignKey(e => e.EmployerProfileId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.WorkerProfile)
                    .WithMany()
                    .HasForeignKey(e => e.WorkerProfileId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<HireCreditPoolEntity>(entity =>
            {
                entity.HasIndex(e => e.EmployerProfileId);
                entity.HasIndex(e => e.BillingPlanId);
                entity.HasIndex(e => e.ExpiryDate);
                entity.HasIndex(e => new { e.EmployerProfileId, e.IsActive });
                entity.HasIndex(e => e.EmployerSubscriptionId);
                entity.HasOne(e => e.EmployerProfile)
                    .WithMany()
                    .HasForeignKey(e => e.EmployerProfileId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.BillingPlan)
                    .WithMany()
                    .HasForeignKey(e => e.BillingPlanId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.EmployerSubscription)
                    .WithMany(s => s.HireCredits)
                    .HasForeignKey(e => e.EmployerSubscriptionId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<HireCreditTransactionEntity>(entity =>
            {
                entity.HasIndex(e => e.HireCreditPoolId);
                entity.HasIndex(e => e.HireRequestId);
                entity.HasIndex(e => e.WorkerProfileId);
                entity.HasIndex(e => new { e.EmployerProfileId, e.WorkerProfileId });
                entity.HasIndex(e => e.ConsumedAt);
                entity.HasOne(e => e.HireCreditPool)
                    .WithMany(c => c.Transactions)
                    .HasForeignKey(e => e.HireCreditPoolId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.EmployerProfile)
                    .WithMany()
                    .HasForeignKey(e => e.EmployerProfileId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.WorkerProfile)
                    .WithMany()
                    .HasForeignKey(e => e.WorkerProfileId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.HireRequest)
                    .WithMany()
                    .HasForeignKey(e => e.HireRequestId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<BillingEntitlementEntity>(entity =>
            {
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => new { e.UserId, e.EntitlementType });
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.ExpiresAt);
                entity.Property(e => e.UserId).HasMaxLength(450);
                entity.Property(e => e.EntitlementType).HasMaxLength(80);
                entity.Property(e => e.Metadata).HasMaxLength(500);
                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<PaymentTransactionEntity>(entity =>
            {
                entity.HasIndex(e => e.PaymentId);
                entity.HasIndex(e => new { e.Provider, e.ProviderReference }).IsUnique().HasFilter("[ProviderReference] <> ''");
                entity.HasIndex(e => e.ProviderTransactionId);
                entity.HasIndex(e => e.Status);
                entity.Property(e => e.Provider).HasMaxLength(80);
                entity.Property(e => e.ProviderReference).HasMaxLength(160);
                entity.Property(e => e.ProviderTransactionId).HasMaxLength(160);
                entity.Property(e => e.TransactionType).HasMaxLength(80);
                entity.Property(e => e.Status).HasMaxLength(50);
                entity.Property(e => e.FailureReason).HasMaxLength(500);
                entity.Property(e => e.RequestPayload).HasMaxLength(500);
                entity.Property(e => e.ResponsePayload).HasMaxLength(1000);
                entity.Property(e => e.Amount).HasPrecision(18, 2);
                entity.HasOne(e => e.Payment)
                    .WithMany()
                    .HasForeignKey(e => e.PaymentId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Sprint 4 — Verification Check Pricing
            modelBuilder.Entity<OccupationVerificationCheckConfigEntity>(entity =>
            {
                entity.HasIndex(e => e.OccupationPricingId);
                entity.HasIndex(e => new { e.OccupationPricingId, e.CheckType }).IsUnique();
                entity.HasIndex(e => e.IsRequired);
                entity.Property(e => e.DisplayLabel).HasMaxLength(200).IsRequired();
                entity.Property(e => e.ProviderHint).HasMaxLength(80);
                entity.Property(e => e.Price).HasPrecision(18, 2);
                entity.HasOne(e => e.OccupationPricing)
                    .WithMany(p => p.VerificationChecks)
                    .HasForeignKey(e => e.OccupationPricingId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
