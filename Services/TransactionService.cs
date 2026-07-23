namespace Akawo.Services;

using Akawo.Common;
using Akawo.DTOs;
using Akawo.Models;
using Akawo.Repositories;

class TransactionService(TransactionRepository repository)
{
    private TransactionRepository _repository = repository;
    public Result<IEnumerable<TransactionWithdrawalDTO>> GetAllAccountTransactions()
    {
        var allTransactionsRes = _repository.FindAllTransactions();
        if (!allTransactionsRes.Success)
            return Result<IEnumerable<TransactionWithdrawalDTO>>.Fail(allTransactionsRes.ErrMsg);

        var allTransactionsAsDTO = allTransactionsRes.Value?.Select(tr => new TransactionWithdrawalDTO(tr));

        return Result<IEnumerable<TransactionWithdrawalDTO>>.Ok(allTransactionsAsDTO!);
    }
    public Result<IEnumerable<TransactionWithdrawalDTO>> GetAccountTransactions(int accountId)
    {
        var accountTransactionsRes = _repository.FindAccountTransactionsById(accountId);
        if (!accountTransactionsRes.Success)
            return Result<IEnumerable<TransactionWithdrawalDTO>>.Fail(accountTransactionsRes.ErrMsg);

        var accountTransactionsAsDTO = accountTransactionsRes.Value?.Select(tr => new TransactionWithdrawalDTO(tr));

        return Result<IEnumerable<TransactionWithdrawalDTO>>.Ok(accountTransactionsAsDTO!);
    }

    public Result CreateTransaction(TransactionCreateDTO tr)
    {
        var id = _repository.GenNextId();
        Transaction newTr = new(id, tr);
        var addTransRes = _repository.AddTransaction(newTr);
        if (!addTransRes.Success) return Result.Fail(addTransRes.ErrMsg);

        return _repository.SaveTransactions();
    }

}