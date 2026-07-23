namespace Akawo.DTOs;

using Akawo.Models;

class TransactionWithdrawalDTO(int accountId, DateTime createdAt, string transactionType, decimal balance) : ITransactionCreateDTO
{
    public int AccountId { get; private set; } = accountId;
    public DateTime CreatedAt { get; private set; } = createdAt;
    public string TransactionType { get; private set; } = transactionType;
    public decimal Balance { get; private set; } = balance;

    public TransactionWithdrawalDTO(Transaction transaction) : this(transaction.AccountId, transaction.CreatedAt, transaction.TransactionType, transaction.Balance) { }
}