namespace Akawo.Services;

using Akawo.Common;
using Akawo.DTOs;
using Akawo.Models;
using Akawo.Repositories;

class TransactionService(ITransactionRepository repository)
{
    private readonly ITransactionRepository _repository = repository;
    public Result<IEnumerable<TransactionDTO>> GetAllAccountTransactions()
    {
        var allTransactionsRes = _repository.FindAllTransactions();
        if (!allTransactionsRes.Success)
            return Result<IEnumerable<TransactionDTO>>.Fail(allTransactionsRes.ErrMsg);

        var allTransactionsAsDTO = allTransactionsRes.Value?.Select(tr => new TransactionDTO(tr));

        return Result<IEnumerable<TransactionDTO>>.Ok(allTransactionsAsDTO!);
    }
    public Result<IEnumerable<TransactionDTO>> GetAccountTransactions(int accountId)
    {
        var accountTransactionsRes = _repository.FindAccountTransactionsById(accountId);
        if (!accountTransactionsRes.Success)
            return Result<IEnumerable<TransactionDTO>>.Fail(accountTransactionsRes.ErrMsg);

        var accountTransactionsAsDTO = accountTransactionsRes.Value?.Select(tr => new TransactionDTO(tr));

        return Result<IEnumerable<TransactionDTO>>.Ok(accountTransactionsAsDTO!);
    }

}