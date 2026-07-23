namespace Akawo.DTOs;

interface ITransactionCreateDTO
{
    public int AccountId { get; }
    public DateTime CreatedAt { get; }
    public string TransactionType { get; }
}