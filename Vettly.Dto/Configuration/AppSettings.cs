// <copyright file="AppSettings.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Configuration
{
    public class AppSettings
    {
        public JWT JWT { get; set; } = new();

        public Cors Cors { get; set; } = new();

        public Google Google { get; set; } = new();

        public Payments Payments { get; set; } = new();

        public PaystackSettings Paystack { get; set; } = new();

        public Admin Admin { get; set; } = new();

        public DemandScoring DemandScoring { get; set; } = new();

        public BillingSettings Billing { get; set; } = new();

        public StorageSettings Storage { get; set; } = new();

        public AzureStorageSettings AzureStorage { get; set; } = new();

        public EmailSettings Email { get; set; } = new();
    }
}
