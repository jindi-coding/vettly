// <copyright file="IPaymentTransactionRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Repositories
{
    using Vettly.Entities;
    using Vettly.Interface.Common;

    /// <summary>
    /// Provides persistence and query operations for payment transaction records.
    /// </summary>
    public interface IPaymentTransactionRepository : IRepositoryBase<PaymentTransactionEntity>
    {
        /// <summary>
        /// Returns all transactions associated with the specified payment.
        /// </summary>
        /// <param name="paymentId">The identifier of the parent payment.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task<List<PaymentTransactionEntity>> GetByPaymentIdAsync(int paymentId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns the transaction matching the given provider name and provider reference, or null if not found.
        /// </summary>
        /// <param name="provider">The name of the payment provider.</param>
        /// <param name="providerReference">The unique reference issued by the payment provider.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task<PaymentTransactionEntity?> GetByProviderReferenceAsync(string provider, string providerReference, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns all transactions that are currently in a pending state and eligible for status polling.
        /// </summary>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task<List<PaymentTransactionEntity>> GetPendingTransactionsAsync(CancellationToken cancellationToken = default);
    }
}
