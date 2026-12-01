using CiCd.Models;
using CiCd.Repositories;

namespace CiCd.Services;

public sealed class BankAccountService(IBankAccountRepository repository) : IBankAccountService
{
    private readonly object _operationLock = new();

    public IReadOnlyList<BankAccount> GetAllAccounts() => repository.GetAll();

    public BankAccount? GetAccountById(Guid id) => repository.GetById(id);

    public BankAccount CreateAccount(string accountHolderName)
    {
        var normalizedName = accountHolderName.Trim();
        string accountNumber;

        lock (_operationLock)
        {
            do
            {
                accountNumber = $"AC{Guid.NewGuid():N}"[..12].ToUpperInvariant();
            }
            while (repository.AccountNumberExists(accountNumber));

            var account = new BankAccount(
                Guid.NewGuid(),
                accountNumber,
                normalizedName,
                0m,
                DateTimeOffset.UtcNow);

            repository.Add(account);
            return account;
        }
    }

    public BankAccountOperationResult Deposit(Guid id, decimal amount) =>
        ChangeBalance(id, amount, isDeposit: true);

    public BankAccountOperationResult Withdraw(Guid id, decimal amount) =>
        ChangeBalance(id, amount, isDeposit: false);

    private BankAccountOperationResult ChangeBalance(Guid id, decimal amount, bool isDeposit)
    {
        if (amount <= 0m)
        {
            return new BankAccountOperationResult(null, false, "Amount must be greater than zero.");
        }

        lock (_operationLock)
        {
            var account = repository.GetById(id);
            if (account is null)
            {
                return new BankAccountOperationResult(null, true, "Account was not found.");
            }

            if (!isDeposit && amount > account.Balance)
            {
                return new BankAccountOperationResult(account, false, "Insufficient funds.");
            }

            if (isDeposit && amount > decimal.MaxValue - account.Balance)
            {
                return new BankAccountOperationResult(account, false, "The deposit exceeds the maximum supported balance.");
            }

            var newBalance = isDeposit
                ? account.Balance + amount
                : account.Balance - amount;

            if (!repository.UpdateBalance(id, newBalance))
            {
                return new BankAccountOperationResult(null, true, "Account was not found.");
            }

            return new BankAccountOperationResult(repository.GetById(id), false, null);
        }
    }
}
