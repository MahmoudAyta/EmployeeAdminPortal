namespace PharmaPOS.Contracts.Events;

public record EmployeeCreatedEvent(Guid Id, string FullName, string Email, string? PhoneNumber, decimal Salary, string Role = "Cashier");
public record EmployeeUpdatedEvent(Guid Id, string FullName, string Email, string? PhoneNumber, decimal Salary, string Role = "Cashier");
public record EmployeeDeletedEvent(Guid Id, string Email);