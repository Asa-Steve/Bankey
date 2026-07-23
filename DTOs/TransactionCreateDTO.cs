namespace Akawo.DTOs;

using System.Runtime.InteropServices;

class TransactionCreateDTO(int accountId, string transactionType, decimal balance, [Optional] string description, [Optional] int recipientAccountId)

{
    public int AccountId { get; private set; } = accountId;
    public int RecipientAccountId { get; private set; } = recipientAccountId;
    public string TransactionType { get; private set; } = transactionType;
    public string Description { get; private set; } = description;
    public decimal Balance { get; private set; } = balance;

}