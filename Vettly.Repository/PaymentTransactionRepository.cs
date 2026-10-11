// <copyright file="PaymentTransactionRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Repository
{
    using Microsoft.EntityFrameworkCore;
    using Vettly.Data.Context;
    using Vettly.Entities;
    using Vettly.Interface.Repositories;
    using Vettly.Repository.Common;

    /// <summary>
    /// EF Core repository implementation for payment transaction records, providing query
    /// methods by payment identifier, provider reference, and pending status.
    /// </summary>
    internal class PaymentTransactionRepository(VettlyContext context) : RepositoryBase<PaymentTransactionEntity>(context), IPaymentTransactionRepository
    {
        /// <summary>
        /// Returns all payment transactions associated with the specified payment.
        /// </summary>
        /// <param name="paymentId">The payment identifier to filter by.</param>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>A list of transactions for the given payment.</returns>
        public async Task<List<PaymentTransactionEntity>> GetByPaymentIdAsync(int paymentId, CancellationToken cancellationToken = default)
        {
            return await this.GetAllAsync(x => x.PaymentId == paymentId, asNoTracking: true);
        }

        /// <summary>
        /// Returns the payment transaction that matches the given payment provider and provider-side
        /// reference identifier, or <c>null</c> if no match is found.
        /// </summary>
        /// <param name="provider">The payment provider name (e.g. "Stripe", "PayFast").</param>
        /// <param name="providerReference">The unique reference identifier assigned by the provider.</param>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>The matching transaction, or <c>null</c>.</returns>
        public async Task<PaymentTransactionEntity?> GetByProviderReferenceAsync(string provider, string providerReference, CancellationToken cancellationToken = default)
        {
            return await this.GetAsync(
                x => x.Provider == provider && x.ProviderReference == providerReference,
                asNoTracking: true);
        }

        /// <summary>
        /// Returns all payment transactions whose status is "Pending".
        /// </summary>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>A list of pending payment transactions.</returns>
        public async Task<List<PaymentTransactionEntity>> GetPendingTransactionsAsync(CancellationToken cancellationToken = default)
        {
            return await this.GetAllAsync(x => x.Status == "Pending", asNoTracking: true);
        }
    }
}
