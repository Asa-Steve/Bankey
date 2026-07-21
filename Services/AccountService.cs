class AccountService(IAccountRepository repository)
{
    private readonly IAccountRepository _repository = repository;

    public Result CreateAccount(AccountCreateDTO userDetails)
    {
        // checking fields
        if (string.IsNullOrEmpty(userDetails.Fullname)) return Result.Fail("Full Name cannot be blank");
        if (string.IsNullOrEmpty(userDetails.Pin)) return Result.Fail("Pin cannot be blank");
        var id = _repository.GetNextId();
        Account newAccount = new(id, userDetails.Fullname, 4000, userDetails.Pin);
        _repository.Add(newAccount);
        return _repository.SaveChanges();
    }

    public AccountDTO? GetAccountDetails(int accountId)
    {
        var account = _repository.FindById(accountId);
        if (account is null) return null;
        return new AccountDTO(account);
    }

    public Result MakeWithdraw(int accountId, decimal amount)
    {
        var account = _repository.FindById(accountId);

        if (account is null)
            return Result.Fail("Account not found");
        var withdrawalStatus = account.Withdraw(amount);
        if (withdrawalStatus.Success) return _repository.SaveChanges();

        return withdrawalStatus;
    }

    public Result Transfer(int accountId, int recipientAccountId, decimal amount)
    {
        var senderAccount = _repository.FindById(accountId);
        var recipientAccount = _repository.FindById(recipientAccountId);


        if (senderAccount is null)
            return Result.Fail("Sender account not found");
        if (recipientAccount is null)
            return Result.Fail("Receiver account not found");

        var withdrawalStatus = senderAccount.Withdraw(amount);

        if (withdrawalStatus.Success)
        {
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
        if (string.IsNullOrEmpty(newPin)) return Result.Fail("New Pin cannot be blank");

        var account = _repository.FindById(accountId);

        if (account is null) return Result.Fail("Account not found");
        var updatePinStatus = account.UpdatePin(newPin);
        if (updatePinStatus.Success) return _repository.SaveChanges();

        return updatePinStatus;
    }
}
