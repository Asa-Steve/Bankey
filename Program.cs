using Akawo.Repositories;
using Akawo.Services;
using Akawo.DTOs;
using System.ComponentModel;
using System.Reflection;
using Akawo.Common;


int choice;
IEnumerable<string> optDescriptions = OptionDescriptions();
do
{
    int optionNum = 1;
    Console.Clear();
    Console.WriteLine($"{new string('=', 30)}");
    Console.WriteLine($"Welcome".PadLeft(19));
    Console.WriteLine($"{new string('=', 30)}");
    foreach (var item in optDescriptions)
    {
        Console.WriteLine($"{optionNum++}.\t{item}");
    }
    Console.Write($"Enter Option: ");
} while (!int.TryParse(Console.ReadLine(), out choice) || choice > optDescriptions.Count());


// accounts
AccountRepository accountRepo = new();
AccountService accountSrv = new(accountRepo);

// transactions
TransactionRepository transactionRepo = new();
TransactionService transactionSrv = new(transactionRepo);



// switching between actions
switch ((Menus)choice)
{
    case Menus.Create_Account:
        {
            var accountDetails = new AccountCreateDTO("Celina Akpana", "1234");
            var (success, errMsg) = accountSrv.CreateAccount(accountDetails);
            if (success)
                Console.WriteLine($"Account Created Successfully");
            else
                Console.WriteLine($"Error: {errMsg}");

            break;
        }
    case Menus.View_Account_Details:
        {
            var accountId = 100_000_003;
            var foundAccount = accountSrv.GetAccountDetails(accountId);
            if (foundAccount is not null) { Console.WriteLine($"Details: {foundAccount.ToString()}"); }
            else { Console.WriteLine($"Account not found"); }
            break;
        }
    case Menus.Withdraw_Cash:
        {
            int targetAccountId = 100_000_001;
            decimal withdrawAmount = 50_000M;
            var (success, errMsg) = accountSrv.MakeWithdraw(targetAccountId, withdrawAmount);
            if (success)
            {
                var tr = new TransactionCreateDTO(100000001, "Withdrawal", 0, "gift for mum and dad");
                transactionSrv.CreateTransaction(tr);
                Console.WriteLine($"Withdrawal Successfully");
            }
            else
                Console.WriteLine($"Error: {errMsg}");
            break;
        }
    case Menus.Deposit_Cash:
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
    case Menus.Transfer_Cash:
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
    case Menus.View_all_accounts:
        {
            var allAccountsRes = accountSrv.GetAllAccountsDetails();
            if (!allAccountsRes.Success)
                Console.WriteLine($"Failed to get all account");
            else
            {
                if (allAccountsRes.Value?.Count() < 1)
                {
                    Console.WriteLine($"No Accounts found.");
                    return;
                }

                foreach (var acc in allAccountsRes.Value!)
                {
                    Console.WriteLine($"{acc}");
                }
            }

            break;
        }
    case Menus.Change_Pin:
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
    case Menus.Change_Account_Name:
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
    case Menus.Close_Account:
        {
            int accountId = 100000001;
            var (success, errMsg) = accountSrv.CloseAccount(accountId);
            if (success)
                Console.WriteLine($"Account Closed Successful");
            else
                Console.WriteLine($"Error: {errMsg}");
            break;
        }
    case Menus.Search_by_name:
        {
            string accountName = "Asadus Stephen";
            Result<AccountDTO>? accountSearchRes = accountSrv.GetAccountByName(accountName);

            if (!accountSearchRes.Success)
                Console.WriteLine($"{accountSearchRes.ErrMsg} for {accountName}");
            else
                Console.WriteLine($"{accountSearchRes.Value}");

            break;
        }

    // case Menus.Transaction_history:
    //     {
    //         var allTransRes = transactionRepo.GetAllTransactions();
    //         if (!allTransRes.Success)
    //         {
    //             Console.WriteLine(allTransRes.ErrMsg);
    //             return;
    //         }
    //         if (allTransRes.Value?.Count() < 1)
    //         {
    //             Console.WriteLine($"No Transactions found");
    //         }
    //         else
    //             foreach (var transaction in allTransRes.Value!)
    //                 Console.WriteLine($"{transaction}");

    //         break;
    //     }
    case Menus.Transaction_history:
        {
            int accountId = 100_000_001;
            var accountTransRes = transactionRepo.FindAccountTransactionsById(accountId);
            if (!accountTransRes.Success)
            {
                Console.WriteLine(accountTransRes.ErrMsg);
                return;
            }
            if (accountTransRes.Value?.Count() < 1)
            {
                Console.WriteLine($"No Transactions found");
            }
            else
                foreach (var transaction in accountTransRes.Value!)
                    Console.WriteLine($"{transaction}");

            break;
        }

}

static IEnumerable<string> OptionDescriptions()
{
    // getting the type
    Type type = typeof(Menus);
    // getting the fields
    FieldInfo[] fields = type.GetFields();

    // a collection of descriptions
    List<string> descriptions = [];
    foreach (var field in fields)
    {
        DescriptionAttribute? fieldDesc = field.GetCustomAttribute<DescriptionAttribute>();
        if (fieldDesc is not null) descriptions.Add(fieldDesc.Description);
    }
    return descriptions;
}

enum Menus
{
    [Description("Create Account")]
    Create_Account = 1,
    [Description("View Account Details")]
    View_Account_Details,
    [Description("View all accounts")]
    View_all_accounts,
    [Description("Search by name")]
    Search_by_name,
    [Description("Withdraw Cash")]
    Withdraw_Cash,
    [Description("Deposit Cash")]
    Deposit_Cash,
    [Description("Transfer Cash")]
    Transfer_Cash,
    [Description("Change Pin")]
    Change_Pin,
    [Description("Change Account Name")]
    Change_Account_Name,
    [Description("View Transaction History")]
    Transaction_history,
    [Description("Close Account")]
    Close_Account
};

