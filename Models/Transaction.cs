namespace Akawo.Models;

public enum TransactionType
{
    Deposit,
    Withdrawal,
    TransferIn,
    TransferOut
}
class Transaction(int id, int accountId, decimal amount, DateTime createdAt, TransactionType transactionType,
string? description = null, int? recipientAccountId = null, int? senderId = null, decimal? balance = null)
{
    public int Id { get; private set; } = id;
    public int AccountId { get; private set; } = accountId;
    public int? RecipientAccountId { get; private set; } = recipientAccountId;
    public int? SenderId { get; private set; } = senderId;

    public DateTime CreatedAt { get; private set; } = createdAt;
    public TransactionType TransactionType { get; private set; } = transactionType;
    public string? Description { get; private set; } = description;
    public decimal? Balance { get; private set; } = balance;
    public decimal Amount { get; private set; } = amount;

    public override string ToString()
    {
        return $"{"Id".PadRight(20)}:{Id}\n{"AccountId".PadRight(20)}:{AccountId}\n{"Initiated On".PadRight(20)}:{CreatedAt}\n{"Type".PadRight(20)}:{TransactionType}\n{"Amount".PadRight(20)}:{Amount}{(Balance is not null ? "\nBalance".PadRight(21) + ":" + Balance : "")}{(Description is not null ? "\nDescription".PadRight(21) + ":" + Description : "")}{(RecipientAccountId is not null ? "\nReceiver AccountId".PadRight(21) + ":" + RecipientAccountId : "")}";
    }

}