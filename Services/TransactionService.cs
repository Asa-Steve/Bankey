namespace Akawo.Services;

using Akawo.Common;
using Akawo.DTOs;
using Akawo.Models;
using Akawo.Repositories;
using Akawo.Interfaces;

class TransactionService(ITransactionRepository repository) : ITransactionService
{
    private readonly ITransactionRepository _repository = repository;

    private Result RecordTransactions(int accountId, decimal amount, decimal balance, TransactionType type, string? description = null, int? recipientAccountId = null, int? senderAccountId = null)
    {
        // add transactions
        Transaction newTransaction = new(
            id: _repository.GetNextId(),
            amount: amount,
            accountId: accountId,
            createdAt: DateTime.Now,
            transactionType: type,
            description: description,
            balance: balance,
            recipientAccountId: recipientAccountId,
            senderAccountId: senderAccountId
        );

        var transRes = _repository.Add(newTransaction);
        if (!transRes.Success) return transRes;
        return _repository.SaveTransactions();
    }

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

        var accountTransactionsAsDTO = accountTransactionsRes.Value!.Select(tr => new TransactionDTO(tr)).ToList();

        return Result<IEnumerable<TransactionDTO>>.Ok(accountTransactionsAsDTO);
    }

    public Result RecordDeposit(int accountId, decimal amount, decimal balance, string? description = null)
    {
        return RecordTransactions(accountId: accountId, amount: amount, balance: balance, type: TransactionType.Deposit, description: description, recipientAccountId: accountId);
    }

    public Result RecordWithdrawal(int accountId, decimal amount, decimal balance)
    {
        return RecordTransactions(accountId: accountId, amount: amount, balance: balance, type: TransactionType.Withdrawal);
    }

    public Result RecordTransferIn(int accountId, decimal amount, decimal balance, string? description, int? senderAccountId)
    {
        return RecordTransactions(accountId: accountId, amount: amount, balance: balance, type: TransactionType.TransferIn, description: description, senderAccountId: senderAccountId);
    }
    public Result RecordTransferOut(int accountId, decimal amount, decimal balance, string? description, int? recipientAccountId)
    {
        return RecordTransactions(accountId: accountId, amount: amount, balance: balance, type: TransactionType.TransferOut, description: description, recipientAccountId: recipientAccountId);
    }
}