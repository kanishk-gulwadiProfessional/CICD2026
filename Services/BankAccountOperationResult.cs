using CiCd.Models;

namespace CiCd.Services;

public sealed record BankAccountOperationResult(
    BankAccount? Account,
    bool NotFound,
    string? Error);
