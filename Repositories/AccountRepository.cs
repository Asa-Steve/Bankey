namespace Akawo.Repositories;

using Akawo.Models;
using Akawo.Common;
using System.Text.Json;

class AccountRepository : IAccountRepository
{
    public int GetNextId() => accounts.Count > 0 ? accounts.Max(a => a.Id) + 1 : 100_000_001;

    private List<Account> accounts = [];
    public readonly string FilePath = Path.Combine(AppContext.BaseDirectory, "accounts.json");

    public AccountRepository()
    {
        var result = LoadAccountData();
        if (!result.Success) throw new Exception(result.ErrMsg);
    }
    private Result LoadAccountData()
    {
        try
        {
            if (!File.Exists(FilePath))
            {
                File.WriteAllText(FilePath, "[]");
                return Result.Ok();
            }

            string accountsAsJson = File.ReadAllText(FilePath);
            accounts = JsonSerializer.Deserialize<List<Account>>(accountsAsJson) ?? [];
            return Result.Ok();
        }
        catch (Exception ex)
        {
            return Result.Fail(ex.Message);
        }
    }

    public Result SaveChanges()
    {
        try
        {
            var accountsAsJson = JsonSerializer.Serialize(accounts, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(FilePath, accountsAsJson);
            return Result.Ok();
        }
        catch (Exception ex)
        {
            return Result.Fail($"Error: {ex.Message}");
        }
    }

    public void Add(Account account)
    {
        accounts.Add(account);
    }

    public Result<Account> FindById(int id)
    {
        var acc = accounts.FirstOrDefault(acc => acc.Id == id);
        return acc is not null ? Result<Account>.Ok(acc) : Result<Account>.Fail("Account not found");
    }

    public Result<List<Account>> FindByName(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return Result<List<Account>>.Fail("Invalid account name");
        var acc = accounts.Where(acc => acc.Fullname.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();
        return acc is not null ? Result<List<Account>>.Ok(acc) : Result<List<Account>>.Fail("Account not found");
    }

    public Result DeleteAccount(int accountId)
    {
        var findRes = FindById(accountId);
        if (!findRes.Success) return Result.Fail(findRes.ErrMsg);
        accounts.Remove(findRes.Value!);
        return Result.Ok();
    }

    public Result UpdateName(int accountId, string newName)
    {
        var findRes = FindById(accountId);
        if (!findRes.Success) return Result.Fail(findRes.ErrMsg);
        Account accounts = findRes.Value!;
        return accounts.UpdateName(newName);
    }


    public IEnumerable<Account> GetAccounts() => accounts;

}
