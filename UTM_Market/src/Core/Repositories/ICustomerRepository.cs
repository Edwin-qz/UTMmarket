using UTM_Market.Core.Entities;

namespace UTM_Market.Core.Repositories;

/// <summary>
/// Defines the persistence contract for the <see cref="Customer"/> entity.
/// Pure domain abstraction optimized for .NET 10 High-Performance streaming and Native AOT.
/// </summary>
public interface ICustomerRepository
{
    /// <summary>
    /// Streams all customers from the database.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>An asynchronous stream of <see cref="Customer"/> objects.</returns>
    IAsyncEnumerable<Customer> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a specific customer by its unique identifier.
    /// </summary>
    /// <param name="id">The database primary key.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The customer if found; otherwise, null.</returns>
    Task<Customer?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a specific customer by its unique email address.
    /// </summary>
    /// <param name="email">The exact email address to search for.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The customer if found; otherwise, null.</returns>
    Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

    /// <summary>
    /// Searches for customers based on multiple criteria.
    /// </summary>
    /// <param name="filter">The filtering criteria.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>An asynchronous stream of customers matching the filter.</returns>
    IAsyncEnumerable<Customer> FindAsync(CustomerFilter filter, CancellationToken cancellationToken = default);

    /// <summary>
    /// Persists a new customer in the system.
    /// </summary>
    /// <param name="customer">The domain object to add.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The persisted customer with its generated identity.</returns>
    Task<Customer> AddAsync(Customer customer, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing customer's information.
    /// </summary>
    /// <param name="customer">The domain object with updated values.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if the update was successful.</returns>
    Task<bool> UpdateAsync(Customer customer, CancellationToken cancellationToken = default);

    /// <summary>
    /// Performs an atomic update of the customer's active status.
    /// </summary>
    /// <param name="id">The customer identifier.</param>
    /// <param name="isActive">The new status value.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if the status was successfully updated.</returns>
    Task<bool> UpdateStatusAsync(int id, bool isActive, CancellationToken cancellationToken = default);
}
