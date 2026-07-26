namespace Akawo.Repositories;

using Akawo.Models;
using Akawo.Common;

interface IAccountRepository
{
    void Add(Account account);
    Result<Account> FindById(int accountId);
    Result<List<Account>> FindByName(string name);
    IEnumerable<Account> GetAccounts();
    int GetNextId();
    Result SaveChanges();
    Result DeleteAccount(int accountId);
    Result UpdateName(int accountId, string newName);

}
