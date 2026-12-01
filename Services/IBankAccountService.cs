using CiCd.Models;

namespace CiCd.Services;

public interface IBankAccountService
{
    IReadOnlyList<BankAccount> GetAllAccounts();
    BankAccount? GetAccountById(Guid id);
    BankAccount CreateAccount(string accountHolderName);
    BankAccountOperationResult Deposit(Guid id, decimal amount);
    BankAccountOperationResult Withdraw(Guid id, decimal amount);
}
