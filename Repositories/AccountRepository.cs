// Repository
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

    public Account? FindById(int id) => accounts.FirstOrDefault(acc => acc.Id == id);

    public IEnumerable<Account> GetAccounts() => accounts;

}
