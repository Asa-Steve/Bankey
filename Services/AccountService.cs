namespace Akawo.Services;

using Akawo.Repositories;
using Akawo.Common;
using Akawo.DTOs;
using Akawo.Models;

class AccountService(IAccountRepository repository)
{
    private readonly IAccountRepository _repository = repository;

    public Result CreateAccount(AccountCreateDTO userDetails)
    {
        // checking fields
        if (string.IsNullOrWhiteSpace(userDetails.Fullname)) return Result.Fail("Full Name cannot be blank");
        if (string.IsNullOrWhiteSpace(userDetails.Pin)) return Result.Fail("Pin cannot be blank");
        var id = _repository.GetNextId();
        Account newAccount = new(id, userDetails.Fullname, 4000, userDetails.Pin);
        _repository.Add(newAccount);
        return _repository.SaveChanges();
    }

    public Result<AccountDTO> GetAccountDetails(int accountId)
    {
        var accountRes = _repository.FindById(accountId);
        if (!accountRes.Success) return Result<AccountDTO>.Fail(accountRes.ErrMsg);
        return Result<AccountDTO>.Ok(new AccountDTO(accountRes.Value!));
    }

    public Result MakeWithdraw(int accountId, decimal amount)
    {
        var accountRes = _repository.FindById(accountId);

        if (!accountRes.Success)
            return Result.Fail(accountRes.ErrMsg);

        Account account = accountRes.Value!;
        var withdrawalStatus = account.Withdraw(amount);
        if (withdrawalStatus.Success) return _repository.SaveChanges();

        return withdrawalStatus;
    }


    public Result MakeDeposit(int accountId, decimal amount)
    {
        var accountRes = _repository.FindById(accountId);
        if (!accountRes.Success) return Result.Fail("Account not found");

        Account account = accountRes.Value!;
        var depositRes = account.Deposit(amount);
        if (depositRes.Success) _repository.SaveChanges();
        return depositRes;
    }

    public Result Transfer(int accountId, int recipientAccountId, decimal amount)
    {
        var senderRes = _repository.FindById(accountId);
        var recipientRes = _repository.FindById(recipientAccountId);


        if (!senderRes.Success)
            return Result.Fail(senderRes.ErrMsg);
        if (!recipientRes.Success)
            return Result.Fail(recipientRes.ErrMsg);


        Account senderAccount = senderRes.Value!;
        var withdrawalStatus = senderAccount.Withdraw(amount);

        if (withdrawalStatus.Success)
        {
            Account recipientAccount = recipientRes.Value!;
            var depositStatus = recipientAccount.Deposit(amount);
            if (depositStatus.Success) return _repository.SaveChanges();

            // withdrawal was successful but deposit failed
            var rollback = senderAccount.Deposit(amount); // return the amount initially debited

            if (!rollback.Success) return Result.Fail("Transfer failed and rollback failed.");
        }

        return withdrawalStatus;
    }

    public Result ChangePin(int accountId, string newPin)
    {
        var accountRes = _repository.FindById(accountId);

        if (!accountRes.Success) return Result.Fail(accountRes.ErrMsg);

        Account account = accountRes.Value!;
        var updatePinStatus = account.UpdatePin(newPin);
        if (updatePinStatus.Success) return _repository.SaveChanges();

        return updatePinStatus;
    }

    public Result CloseAccount(int accountId)
    {
        var accountRes = _repository.DeleteAccount(accountId);
        if (accountRes.Success) _repository.SaveChanges();
        return Result.Ok();
    }

    public Result<IEnumerable<AccountDTO>> GetAllAccountsDetails()
    {
        var accounts = _repository.GetAccounts().Select(acc => new AccountDTO(acc));
        return Result<IEnumerable<AccountDTO>>.Ok(accounts is null ? [] : accounts);
    }

    public Result ChangeAccName(int accountId, string newName)
    {
        var accountRes = _repository.UpdateName(accountId, newName);
        if (accountRes.Success) _repository.SaveChanges();
        return Result.Ok();
    }

    public Result<AccountDTO> GetAccountByName(string name)
    {
        var accountSearchRes = _repository.FindByName(name);
        if (!accountSearchRes.Success)
            return Result<AccountDTO>.Fail(accountSearchRes.ErrMsg);

        return Result<AccountDTO>.Ok(new AccountDTO(accountSearchRes.Value!));
    }
}
