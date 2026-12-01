using CiCd.Models;

namespace CiCd.Repositories;

public interface IBankAccountRepository
{
    IReadOnlyList<BankAccount> GetAll();
    BankAccount? GetById(Guid id);
    bool AccountNumberExists(string accountNumber);
    void Add(BankAccount account);
    bool UpdateBalance(Guid id, decimal balance);
}
