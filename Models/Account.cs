namespace Akawo.Models;

using Akawo.Common;

class Account(int id, string fullname, decimal balance, string pin)
{
    public int Id { get; private set; } = id;
    public string Fullname { get; private set; } = fullname;
    public decimal Balance { get; private set; } = balance;
    public string Pin { get; private set; } = pin;


    public Result Deposit(decimal amount)
    {
        if (amount > 0)
        {
            Balance += amount;
            return Result.Ok();
        }
        return Result.Fail("Amount must be greater than zero.");
    }

    public Result Withdraw(decimal amount)
    {
        if (amount > Balance)
            return Result.Fail("Insufficient Balance");

        if (amount > 0)
        {
            Balance -= amount;
            return Result.Ok();
        }

        return Result.Fail("Amount must be greater than zero.");
    }

    public Result UpdatePin(string newPin)
    {
        if (string.IsNullOrEmpty(newPin)) return Result.Fail("New Pin cannot be blank");
        if (newPin == Pin) return Result.Fail("New PIN must be different from old.");

        // updating
        Pin = newPin;
        return Result.Ok();
    }

    public Result UpdateName(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName)) return Result.Fail("Name can not be blank");
        Fullname = newName;
        return Result.Ok();
    }
    public override string ToString()
    {
        return $"Id: {Id}, Full Name: {Fullname}, Balance: {Balance:C}";
    }
}
