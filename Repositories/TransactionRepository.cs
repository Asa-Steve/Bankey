namespace Akawo.Repositories;

using System;
using System.Text.Json;
using Akawo.Common;
using Akawo.Models;

class TransactionRepository : ITransactionRepository
{
    private readonly string filePath = Path.Combine(AppContext.BaseDirectory, "transactions.json");
    private readonly List<Transaction> transactions = [];


    public Result<IEnumerable<Transaction>> FindAllTransactions() =>
    Result<IEnumerable<Transaction>>.Ok(transactions);

    public Result<IEnumerable<Transaction>> FindAccountTransactionsById(int accountId)
    {
        var accountTrans = transactions.Where(tr => tr.AccountId == accountId).ToList();
        return Result<IEnumerable<Transaction>>.Ok(accountTrans);
    }

    public TransactionRepository()
    {
        var loadTranRes = LoadTransactions();
        if (!loadTranRes.Success)
            throw new Exception($"Error: Failed to load transactions\nReason: {loadTranRes.ErrMsg}");

        transactions = loadTranRes.Value!;
    }

    public Result Add(Transaction tr)
    {
        transactions.Add(tr);
        return Result.Ok();
    }

    private Result<List<Transaction>> LoadTransactions()
    {
        try
        {
            if (!File.Exists(filePath))
            {
                File.WriteAllText(filePath, "[]");
                return Result<List<Transaction>>.Ok([]);
            }

            var transactionAsJson = File.ReadAllText(filePath);

            var loadedTransactions = JsonSerializer.Deserialize<List<Transaction>>(transactionAsJson) ?? transactions;
            return Result<List<Transaction>>.Ok(loadedTransactions);

        }
        catch (Exception ex)
        {
            return Result<List<Transaction>>.Fail(ex.Message);
        }
    }

    public Result SaveTransactions()
    {
        try
        {
            File.WriteAllText(filePath, JsonSerializer.Serialize(transactions, new JsonSerializerOptions { WriteIndented = true }));
            return Result.Ok();
        }
        catch (Exception ex)
        {
            return Result.Fail(ex.Message);
        }
    }

    public int GetNextId() => transactions.Count > 0 ? transactions.Max(tr => tr.Id) + 1 : 1;
}