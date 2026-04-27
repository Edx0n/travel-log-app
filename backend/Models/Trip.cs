namespace TravelLog.Models;

public record Trip(Guid Id, string Destination, DateTime ArrivalDate, DateTime DepartureDate, string PhotoUrl, List<Expense> Expenses);
public record Expense(string Description, decimal Amount, string Category);
public record CreateTripRequest(string Destination, DateTime ArrivalDate, DateTime DepartureDate, string PhotoUrl, List<Expense> Expenses);
public record ExpenseSummary(string Category, decimal TotalAmount);