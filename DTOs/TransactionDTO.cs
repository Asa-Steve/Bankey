namespace Akawo.DTOs;

using Akawo.Models;
class TransactionDTO(int id, int accountId, DateTime createdAt, TransactionType transactionType, string? description, decimal? balance, decimal amount, int? senderAccountId = null, int? recipientAccountId = null)
{
    public int Id { get; private set; } = id;
    public int AccountId { get; private set; } = accountId;
    public DateTime CreatedAt { get; private set; } = createdAt;
    public int? SenderAccountId { get; private set; } = senderAccountId;
    public int? RecipientAccountId { get; private set; } = recipientAccountId;
    public string? Description { get; private set; } = description;
    public TransactionType TransactionType { get; private set; } = transactionType;
    public decimal? Balance { get; private set; } = balance;
    public decimal Amount { get; private set; } = amount;

    public TransactionDTO(Transaction transaction) : this(transaction.Id, transaction.AccountId, transaction.CreatedAt, transaction.TransactionType, transaction.Description, transaction.Balance, transaction.Amount, transaction.SenderAccountId, transaction.RecipientAccountId) { }


    public override string ToString()
    {
        return $"{"Id",-20}:{Id}\n{"AccountId",-20}:{AccountId}\n{"Initiated On",-20}:{CreatedAt}\n{"Type",-20}:{TransactionType}\n{"Amount",-20}:{Amount}{(Balance is not null ? "\nBalance".PadRight(21) + ":" + Balance : "")}{(Description is not null ? "\nDescription".PadRight(21) + ":" + Description : "")}{(RecipientAccountId is not null ? "\nReceiver AccountId".PadRight(21) + ":" + RecipientAccountId : "")}";
    }

}