namespace Akawo.Services;

using Akawo.Repositories;
using Akawo.Common;
using Akawo.DTOs;
using Akawo.Models;

class AccountService(IAccountRepository accountRepo, ITransactionRepository transactionRepo)
{
    private readonly IAccountRepository _accountRepo = accountRepo;
    private readonly ITransactionRepository _transactionRepo = transactionRepo;

    private Result SaveTransactions(int accountId, decimal amount, TransactionType type, decimal balance, string? description, int? recipientAccountId = null, int? senderAccountId = null)
    {
        // add transactions
        Transaction newTransaction = new(
            id: _transactionRepo.GetNextId(),
            amount: amount,
            accountId: accountId,
            createdAt: DateTime.Now,
            transactionType: type,
            description: description,
            balance: balance,
            recipientAccountId: recipientAccountId,
            senderId: senderAccountId
        );

        var transRes = _transactionRepo.Add(newTransaction);
        if (!transRes.Success) return transRes;
        return _transactionRepo.SaveTransactions();
    }

    public Result CreateAccount(AccountCreateDTO userDetails)
    {
        // checking fields
        if (string.IsNullOrWhiteSpace(userDetails.Fullname)) return Result.Fail("Full Name cannot be blank");
        if (string.IsNullOrWhiteSpace(userDetails.Pin)) return Result.Fail("Pin cannot be blank");
        var id = _accountRepo.GetNextId();
        Account newAccount = new(id, userDetails.Fullname, 4000, userDetails.Pin);
        _accountRepo.Add(newAccount);
        return _accountRepo.SaveChanges();
    }

    public Result<AccountDTO> GetAccountDetails(int accountId)
    {
        var accountRes = _accountRepo.FindById(accountId);
        if (!accountRes.Success) return Result<AccountDTO>.Fail(accountRes.ErrMsg);
        return Result<AccountDTO>.Ok(new AccountDTO(accountRes.Value!));
    }

    public Result MakeWithdrawal(int accountId, decimal amount, string? description = null)
    {
        var accountRes = _accountRepo.FindById(accountId);

        if (!accountRes.Success)
            return Result.Fail(accountRes.ErrMsg);

        Account account = accountRes.Value!;
        var withdrawalStatus = account.Withdraw(amount);

        if (!withdrawalStatus.Success) return withdrawalStatus;
        var saveRes = _accountRepo.SaveChanges();

        // handling transaction after saving
        if (!saveRes.Success) return saveRes;
        // add transactions
        return SaveTransactions(
            amount: amount,
            accountId: accountId,
            type: TransactionType.Withdrawal,
            description: description,
            balance: account.Balance
        );
    }

    public Result MakeDeposit(int accountId, decimal amount, string? description = null)
    {
        var accountRes = _accountRepo.FindById(accountId);
        if (!accountRes.Success) return Result.Fail("Account not found");

        Account account = accountRes.Value!;
        var depositRes = account.Deposit(amount);
        if (!depositRes.Success) return depositRes;
        var saveRes = _accountRepo.SaveChanges();
        if (!saveRes.Success) return saveRes;

        // add transactions
        return SaveTransactions(
            amount: amount,
            accountId: accountId,
            type: TransactionType.Deposit,
            description: description,
            balance: account.Balance,
            recipientAccountId: accountId
        );
    }

    public Result Transfer(int accountId, int recipientAccountId, decimal amount, string? description = null)
    {
        var senderRes = _accountRepo.FindById(accountId);
        var recipientRes = _accountRepo.FindById(recipientAccountId);

        if (!senderRes.Success || !recipientRes.Success)
            return !senderRes.Success ? Result.Fail(senderRes.ErrMsg) : Result.Fail(recipientRes.ErrMsg);

        Account senderAccount = senderRes.Value!;
        var withdrawalStatus = senderAccount.Withdraw(amount);

        if (!withdrawalStatus.Success) return withdrawalStatus;

        Account recipientAccount = recipientRes.Value!;
        var depositStatus = recipientAccount.Deposit(amount);
        if (!depositStatus.Success)
        {
            // withdrawal was successful but deposit failed
            var rollback = senderAccount.Deposit(amount); // return the amount initially debited

            if (!rollback.Success) return Result.Fail("Transfer failed and rollback failed.");
        }

        var saveRes = _accountRepo.SaveChanges();
        if (!saveRes.Success) return saveRes;

        // creating transactions
        var senderTransRes = SaveTransactions(
            amount: amount,
            accountId: accountId,
            senderAccountId: accountId,
            type: TransactionType.TransferOut,
            description: description,
            balance: senderAccount.Balance,
            recipientAccountId: recipientAccountId
        );
        var recipientTransRes = SaveTransactions(
            amount: amount,
            accountId: recipientAccountId,
            type: TransactionType.TransferIn,
            description: description,
            balance: recipientAccount.Balance,
            senderAccountId: accountId,
            recipientAccountId: recipientAccountId
        );
        if (!senderTransRes.Success || !recipientTransRes.Success) return !senderTransRes.Success ? senderTransRes : recipientTransRes;

        return saveRes;
    }

    public Result ChangePin(int accountId, string newPin)
    {
        var accountRes = _accountRepo.FindById(accountId);

        if (!accountRes.Success) return Result.Fail(accountRes.ErrMsg);

        Account account = accountRes.Value!;
        var updatePinStatus = account.UpdatePin(newPin);
        if (updatePinStatus.Success) return _accountRepo.SaveChanges();

        return updatePinStatus;
    }

    public Result CloseAccount(int accountId)
    {
        var accountRes = _accountRepo.DeleteAccount(accountId);
        if (!accountRes.Success) return accountRes;
        return _accountRepo.SaveChanges();
    }

    public Result<IEnumerable<AccountDTO>> GetAllAccountsDetails()
    {
        var accounts = _accountRepo.GetAccounts().Select(acc => new AccountDTO(acc));
        return Result<IEnumerable<AccountDTO>>.Ok(accounts);
    }

    public Result ChangeAccName(int accountId, string newName)
    {
        var accountRes = _accountRepo.UpdateName(accountId, newName);
        if (!accountRes.Success) return accountRes;
        return _accountRepo.SaveChanges();
    }

    public Result<List<AccountDTO>> GetAccountsByName(string name)
    {
        var accountSearchRes = _accountRepo.FindByName(name);
        if (!accountSearchRes.Success)
            return Result<List<AccountDTO>>.Fail(accountSearchRes.ErrMsg);

        var accountAsDto = accountSearchRes.Value is not null ? accountSearchRes.Value.Select(acc => new AccountDTO(acc)).ToList() : [];
        return Result<List<AccountDTO>>.Ok(accountAsDto);
    }
}
