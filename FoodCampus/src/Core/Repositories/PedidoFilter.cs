using System;

namespace FoodCampus.Core.Repositories;

/// <summary>
/// Criteria for filtering orders. Optimized for Native AOT.
/// </summary>
/// <param name="UserId">Optional filter by specific user.</param>
/// <param name="FromDate">Start date for the search range.</param>
/// <param name="ToDate">End date for the search range.</param>
public record PedidoFilter(long? UserId = null, DateTime? FromDate = null, DateTime? ToDate = null)
{
    // Validation using C# 14 'field' keyword for the Date range logic
    public DateTime? ToDate 
    { 
        get => field; 
        init => field = (value >= FromDate) ? value : throw new ArgumentException("End date cannot be earlier than start date."); 
    } = ToDate;
}
