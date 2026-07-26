namespace Akawo.Interfaces;

using Akawo.Common;
using Akawo.Models;
using Akawo.DTOs;
interface ITransactionService
{
    public Result RecordDeposit(int accountId, decimal amount, decimal balance, string? description);

    public Result RecordWithdrawal(int accountId, decimal amount, decimal balance);

    public Result RecordTransferIn(int accountId, decimal amount, decimal balance, string? description, int? senderAccountId);
    public Result RecordTransferOut(int accountId, decimal amount, decimal balance, string? description, int? recipientAccountId);

    public Result<IEnumerable<TransactionDTO>> GetAccountTransactions(int accountId);
}