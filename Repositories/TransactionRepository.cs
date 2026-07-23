namespace Akawo.Repositories;

using System;
using System.Text.Json;
using Akawo.Common;
using Akawo.Models;
using Akawo.DTOs;

class TransactionRepository : ITransactionRepository
{
    private readonly string filePath = Path.Combine(AppContext.BaseDirectory, "transactions.json");
    private readonly List<Transaction> transactions = [];


    public Result<IEnumerable<Transaction>> FindAllTransactions() =>
    Result<IEnumerable<Transaction>>.Ok(transactions);

    public Result<IEnumerable<Transaction>> FindAccountTransactionsById(int accountId)
    {
        var accountTrans = transactions.Where(tr => tr.AccountId == accountId);
        return Result<IEnumerable<Transaction>>.Ok(accountTrans);
    }

    public TransactionRepository()
    {
        var loadTranRes = LoadTransactions();
        if (!loadTranRes.Success)
            throw new Exception(loadTranRes.ErrMsg);

        transactions = loadTranRes.Value!;
    }

    public Result AddTransaction(Transaction tr)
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
            return Result<List<Transaction>>.Ok(JsonSerializer.Deserialize<List<Transaction>>(transactionAsJson) ?? transactions);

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

    public int GenNextId() => transactions.Any() ? transactions.Max(tr => tr.Id) + 1 : 1;
}