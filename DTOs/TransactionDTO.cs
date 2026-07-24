namespace Akawo.DTOs;

using Akawo.Models;

class TransactionDTO(int accountId, DateTime createdAt, TransactionType transactionType, decimal balance, decimal amount, int? senderId = null)
{
    public int AccountId { get; private set; } = accountId;
    public DateTime CreatedAt { get; private set; } = createdAt;
    public int? SenderId { get; private set; } = senderId;
    public TransactionType TransactionType { get; private set; } = transactionType;
    public decimal Balance { get; private set; } = balance;
    public decimal Amount { get; private set; } = amount;

    public TransactionDTO(Transaction transaction) : this(transaction.AccountId, transaction.CreatedAt, transaction.TransactionType, transaction.Balance ?? default, transaction.Amount, transaction.SenderId) { }
}