using CiCd.Models;

namespace CiCd.Repositories;

public sealed class InMemoryBankAccountRepository : IBankAccountRepository
{
    private readonly List<BankAccount> _accounts = [];
    private readonly object _sync = new();

    public IReadOnlyList<BankAccount> GetAll()
    {
        lock (_sync)
        {
            return _accounts.ToArray();
        }
    }

    public BankAccount? GetById(Guid id)
    {
        lock (_sync)
        {
            return _accounts.FirstOrDefault(account => account.Id == id);
        }
    }

    public bool AccountNumberExists(string accountNumber)
    {
        lock (_sync)
        {
            return _accounts.Any(account => account.AccountNumber == accountNumber);
        }
    }

    public void Add(BankAccount account)
    {
        lock (_sync)
        {
            _accounts.Add(account);
        }
    }

    public bool UpdateBalance(Guid id, decimal balance)
    {
        lock (_sync)
        {
            var index = _accounts.FindIndex(account => account.Id == id);
            if (index < 0)
            {
                return false;
            }

            _accounts[index] = _accounts[index] with { Balance = balance };
            return true;
        }
    }
}
