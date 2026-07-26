using System.Globalization;

namespace Akawo.Models;

public enum TransactionType
{
    Deposit,
    Withdrawal,
    TransferIn,
    TransferOut
}
class Transaction(int id, int accountId, decimal amount, DateTime createdAt, TransactionType transactionType,
string? description = null, int? recipientAccountId = null, int? senderAccountId = null, decimal? balance = null)
{
    public int Id { get; private set; } = id;
    public int AccountId { get; private set; } = accountId;
    public int? RecipientAccountId { get; private set; } = recipientAccountId;
    public int? SenderAccountId { get; private set; } = senderAccountId;
    public DateTime CreatedAt { get; private set; } = createdAt;
    public string? Description { get; private set; } = description;
    public TransactionType TransactionType { get; private set; } = transactionType;
    public decimal? Balance { get; private set; } = balance;
    public decimal Amount { get; private set; } = amount;

}