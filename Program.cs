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


// accounts && transactions Repo
AccountRepository accountRepo = new();
TransactionRepository transactionRepo = new();

// services
TransactionService transactionSrv = new(transactionRepo);
AccountService accountSrv = new(accountRepo, transactionSrv);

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
            int targetAccountId = 100_000_002;
            decimal withdrawAmount = 50_000M;
            var (success, errMsg) = accountSrv.MakeWithdrawal(targetAccountId, withdrawAmount);
            if (success)
                Console.WriteLine($"Withdrawal Successfully");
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
            decimal transferAmount = 550M;
            string description = "this is for your monthly upkeep";

            var (success, errMsg) = accountSrv.Transfer(targetAccountId, recipientAccountId, transferAmount, description);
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
            string accountName = "Asadu";
            Result<List<AccountDTO>>? accountSearchRes = accountSrv.GetAccountsByName(accountName);

            if (!accountSearchRes.Success)
                Console.WriteLine($"{accountSearchRes.ErrMsg} for {accountName}");
            else
                foreach (var acc in accountSearchRes.Value!)
                    Console.WriteLine(acc.ToString());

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
            var accountTransRes = accountSrv.GetTransactionsHistory(accountId);

            if (!accountTransRes.Success)
            {
                Console.WriteLine(accountTransRes.ErrMsg);
                return;
            }
            if (accountTransRes.Value?.Count() < 1)
                Console.WriteLine($"No Transactions found");
            else
                foreach (var transaction in accountTransRes.Value!)
                    Console.WriteLine($"{transaction} \n{new string('-', 40)}");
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

