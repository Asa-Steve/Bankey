namespace Akawo.DTOs;

using System.Globalization;
using Akawo.Models;

class AccountDTO(int id, string fullName, decimal balance)
{
    public int Id { get; set; } = id;
    public string Fullname { get; set; } = fullName;
    public decimal Balance { get; set; } = balance;

    public AccountDTO(Account acc) : this(acc.Id, acc.Fullname, acc.Balance) { }

    public override string ToString()
    {
        CultureInfo NG = new("en-NG");
        return $"Id: {Id}, Full Name: {Fullname}, Balance: {Balance.ToString("C", NG)}";
    }
}
