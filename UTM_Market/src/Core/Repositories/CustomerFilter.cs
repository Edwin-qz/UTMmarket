namespace UTM_Market.Core.Repositories;

/// <summary>
/// Criteria object for searching customers. 
/// Designed as a record for immutability and zero-allocation overhead.
/// </summary>
/// <param name="FullName">Partial match for the customer's full name.</param>
/// <param name="Email">Partial match for the customer's email.</param>
/// <param name="IsActive">Filter by activation status.</param>
public record CustomerFilter(
    string? FullName = null,
    string? Email = null,
    bool? IsActive = null);
