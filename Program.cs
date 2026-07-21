// 
string[] menus = ["Create Account", "View Account Details", "Withdraw Cash", "Transfer Cash", "Change Pin"];
int choice;
do
{
    int optionNum = 1;
    Console.Clear();
    Console.WriteLine($"========================");
    Console.WriteLine($"Welcome".PadLeft(16));
    Console.WriteLine($"========================");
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
            var (success, _) = accountSrv.CreateAccount(accountDetails);
            if (success)
            {
                Console.WriteLine($"Account Created Successfully");
            }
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
            if (!success)
                Console.WriteLine($"Error: {errMsg}");
            break;
        }
    case 4:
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
    case 5:
        {
            int targetAccountId = 100_000_001;
            string newPin = "1432";

            var (success, errMsg) = accountSrv.ChangePin(targetAccountId, newPin);
            if (!success)
                Console.WriteLine($"Error: {errMsg}");
            break;
        }
}


