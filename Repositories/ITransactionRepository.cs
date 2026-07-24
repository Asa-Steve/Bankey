namespace Akawo.Repositories;

using Akawo.Common;
using Akawo.Models;
interface ITransactionRepository
{
    Result<IEnumerable<Transaction>> FindAllTransactions();
    Result<IEnumerable<Transaction>> FindAccountTransactionsById(int accountId);
    public Result Add(Transaction tr);
    int GetNextId();
    public Result SaveTransactions();
}