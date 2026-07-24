namespace Akawo.DTOs;

class TransactionCreateDTO(int accountId, string transactionType, decimal balance, decimal amount, string? description = null, int? recipientAccountId = null)

{
    public int AccountId { get; private set; } = accountId;
    public int? RecipientAccountId { get; private set; } = recipientAccountId;
    public string TransactionType { get; private set; } = transactionType;
    public string? Description { get; private set; } = description;
    public decimal? Balance { get; private set; } = balance;
    public decimal Amount { get; private set; } = amount;

}