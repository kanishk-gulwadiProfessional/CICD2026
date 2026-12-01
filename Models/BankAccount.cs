namespace CiCd.Models;

public sealed record BankAccount(
    Guid Id,
    string AccountNumber,
    string AccountHolderName,
    decimal Balance,
    DateTimeOffset CreatedAt);
