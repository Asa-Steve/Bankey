namespace Akawo.Interfaces;

using Akawo.DTOs;
using Akawo.Common;

interface IAccountService
{
    public Result CreateAccount(AccountCreateDTO userDetails);
    public Result MakeWithdrawal(int accountId, decimal amount, string? description = null);
    public Result MakeDeposit(int accountId, decimal amount, string? description = null);
    public Result Transfer(int accountId, int recipientAccountId, decimal amount, string? description = null);
    public Result ChangePin(int accountId, string newPin);
    public Result CloseAccount(int accountId);
    public Result<IEnumerable<AccountDTO>> GetAllAccountsDetails();
    public Result ChangeAccName(int accountId, string newName);
    public Result<AccountDTO> GetAccountDetails(int accountId);
}