namespace Akawo.Models;

using System.Runtime.InteropServices;
using Akawo.DTOs;

class Transaction(int id, int accountId, decimal balance, DateTime createdAt, string transactionType, [Optional] string description, [Optional] int recipientAccountId)
{
    public int Id { get; private set; } = id;
    public int AccountId { get; private set; } = accountId;
    public int RecipientAccountId { get; private set; } = recipientAccountId;

    public DateTime CreatedAt { get; private set; } = createdAt;
    public string TransactionType { get; private set; } = transactionType;
    public string Description { get; private set; } = description;
    public decimal Balance { get; private set; } = balance;

    public Transaction(int newid, TransactionCreateDTO tr) :
    this(newid, tr.AccountId, tr.Balance, DateTime.Now, tr.TransactionType, tr.Description)
    { }

}