using Akawo.Repositories;
using Akawo.Services;
using Akawo.DTOs;


string[] menus = ["Create Account", "View Account Details", "Withdraw Cash", "Deposit Cash", "Transfer Cash", "Change Pin", "Change Account Name", "Close Account"];
int choice;
do
{
    int optionNum = 1;
    Console.Clear();
    Console.WriteLine($"{new string('=', 30)}");
    Console.WriteLine($"Welcome".PadLeft(19));
    Console.WriteLine($"{new string('=', 30)}");
    foreach (var item in menus)
    {
        Console.WriteLine($"{optionNum++}.\t{item}");
    }
    Console.Write($"Enter Option: ");
} while (!int.TryParse(Console.ReadLine(), out choice) || choice > menus.Length);

var accountRepo = new AccountRepository();
var accountSrv = new AccountService(accountRepo);

// switching between actions
switch (choice)
{
    case 1:
        {
            var accountDetails = new AccountCreateDTO("Celina Akpana", "1234");
            var (success, errMsg) = accountSrv.CreateAccount(accountDetails);
            if (success)
                Console.WriteLine($"Account Created Successfully");
            else
                Console.WriteLine($"Error: {errMsg}");

            break;
        }
    case 2:
        {
            var accountId = 100_000_003;
            var foundAccount = accountSrv.GetAccountDetails(accountId);
            if (foundAccount is not null) { Console.WriteLine($"Details: {foundAccount.ToString()}"); }
            else { Console.WriteLine($"Account not found"); }
            break;
        }
    case 3:
        {
            int targetAccountId = 100_000_001;
            decimal withdrawAmount = 50_000M;
            var (success, errMsg) = accountSrv.MakeWithdraw(targetAccountId, withdrawAmount);
            if (success)
                Console.WriteLine($"Withdrawal Successfully");
            else
                Console.WriteLine($"Error: {errMsg}");
            break;
        }
    case 4:
        {
            int targetAccountId = 100_000_001;
            decimal withdrawAmount = 50_000M;
            var (success, errMsg) = accountSrv.MakeDeposit(targetAccountId, withdrawAmount);
            if (success)
                Console.WriteLine($"Deposit Successfully");
            else
                Console.WriteLine($"Error: {errMsg}");
            break;
        }
    case 5:
        {
            int targetAccountId = 100_000_001;
            int recipientAccountId = 100_000_002;
            decimal withdrawAmount = 550M;

            var (success, errMsg) = accountSrv.Transfer(targetAccountId, recipientAccountId, withdrawAmount);
            if (success)
                Console.WriteLine($"Transfer Successful");
            else
                Console.WriteLine($"Error: {errMsg}");

            break;
        }
    case 6:
        {
            int targetAccountId = 100_000_001;
            string newPin = "";

            var (success, errMsg) = accountSrv.ChangePin(targetAccountId, newPin);
            if (success)
                Console.WriteLine($"Pin Changed Successful");
            else
                Console.WriteLine($"Error: {errMsg}");
            break;
        }
    case 7:
        {
            int accountId = 100000001;
            string newName = "Asapoko";
            var (success, errMsg) = accountSrv.ChangeAccName(accountId, newName);
            if (success)
                Console.WriteLine($"Account name Updated Successful");
            else
                Console.WriteLine($"Error: {errMsg}");
            break;
        }
    case 8:
        {
            int accountId = 100000001;
            var (success, errMsg) = accountSrv.CloseAccount(accountId);
            if (success)
                Console.WriteLine($"Account Deleted Successful");
            else
                Console.WriteLine($"Error: {errMsg}");
            break;
        }
}
