interface IAccountRepository
{
    void Add(Account account);
    Account? FindById(int id);
    IEnumerable<Account> GetAccounts();
    int GetNextId();
    Result SaveChanges();
}
